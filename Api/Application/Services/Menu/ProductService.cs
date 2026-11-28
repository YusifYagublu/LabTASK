namespace Api.Application.Services.Menu;

/// <summary>
/// <see cref="IProductService"/> interfeysinin biznes məntiqi implementasiyası.
/// </summary>
public class ProductService(
    IGenericRepository<Product> productRepository,
    IGenericRepository<Category> categoryRepository,
    IGenericRepository<Ingredient> ingredientRepository,
    IGenericRepository<ProductIngredient> productIngredientRepository) : IProductService
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<ProductResponse>> GetAvailableAsync(
        Guid? categoryId = null,
        CancellationToken cancellationToken = default)
    {
        var query = productRepository.Query()
            .Include(p => p.Category)
            .Include(p => p.ProductIngredients)
                .ThenInclude(pi => pi.Ingredient)
            .Where(p => p.IsAvailable && p.Category.IsActive);

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        var products = await query
            .OrderBy(p => p.Category.DisplayOrder)
            .ThenBy(p => p.Name)
            .ToListAsync(cancellationToken);

        return products.Select(MapToResponse).ToList();
    }

    /// <inheritdoc />
    public async Task<ProductResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.Query()
            .Include(p => p.Category)
            .Include(p => p.ProductIngredients)
                .ThenInclude(pi => pi.Ingredient)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new NotFoundException("Məhsul tapılmadı.");

        return MapToResponse(product);
    }

    /// <inheritdoc />
    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        if (request.BasePrice < 0)
        {
            throw new BusinessRuleException("Məhsulun baza qiyməti mənfi ola bilməz.");
        }

        var categoryExists = await categoryRepository.AnyAsync(c => c.Id == request.CategoryId, cancellationToken);
        if (!categoryExists)
        {
            throw new NotFoundException("Seçilmiş kateqoriya tapılmadı.");
        }

        await ValidateIngredientRulesAsync(request.Ingredients, cancellationToken);

        var product = new Product
        {
            CategoryId = request.CategoryId,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            BasePrice = request.BasePrice,
            ImageUrl = request.ImageUrl?.Trim(),
            IsAvailable = request.IsAvailable
        };

        await productRepository.AddAsync(product, cancellationToken);

        foreach (var rule in request.Ingredients)
        {
            var productIngredient = new ProductIngredient
            {
                ProductId = product.Id,
                IngredientId = rule.IngredientId,
                IsDefault = rule.IsDefault,
                IsRemovable = rule.IsRemovable,
                IsAddableAsExtra = rule.IsAddableAsExtra,
                CustomExtraPrice = rule.CustomExtraPrice
            };
            await productIngredientRepository.AddAsync(productIngredient, cancellationToken);
        }

        await productRepository.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(product.Id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ProductResponse> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        if (request.BasePrice < 0)
        {
            throw new BusinessRuleException("Məhsulun baza qiyməti mənfi ola bilməz.");
        }

        var product = await productRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Məhsul tapılmadı.");

        var categoryExists = await categoryRepository.AnyAsync(c => c.Id == request.CategoryId, cancellationToken);
        if (!categoryExists)
        {
            throw new NotFoundException("Seçilmiş kateqoriya tapılmadı.");
        }

        product.CategoryId = request.CategoryId;
        product.Name = request.Name.Trim();
        product.Description = request.Description?.Trim();
        product.BasePrice = request.BasePrice;
        product.ImageUrl = request.ImageUrl?.Trim();
        product.IsAvailable = request.IsAvailable;

        productRepository.Update(product);

        if (request.Ingredients is not null)
        {
            await ValidateIngredientRulesAsync(request.Ingredients, cancellationToken);
            await SyncProductIngredientsAsync(product.Id, request.Ingredients, cancellationToken);
        }

        await productRepository.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(product.Id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Məhsul tapılmadı.");

        var links = await productIngredientRepository.Query(asNoTracking: false)
            .Where(pi => pi.ProductId == id)
            .ToListAsync(cancellationToken);

        foreach (var link in links)
        {
            productIngredientRepository.SoftDelete(link);
        }

        productRepository.SoftDelete(product);
        await productRepository.SaveChangesAsync(cancellationToken);
    }

    private async Task ValidateIngredientRulesAsync(
        IReadOnlyList<ProductIngredientRuleRequest> rules,
        CancellationToken cancellationToken)
    {
        if (rules.Count == 0)
        {
            return;
        }

        var duplicateIngredientIds = rules
            .GroupBy(r => r.IngredientId)
            .Any(g => g.Count() > 1);

        if (duplicateIngredientIds)
        {
            throw new BusinessRuleException("Eyni inqrediyent bir məhsula birdən çox dəfə əlavə edilə bilməz.");
        }

        foreach (var rule in rules)
        {
            if (!rule.IsDefault && rule.IsRemovable)
            {
                throw new BusinessRuleException("Standart tərkibdə olmayan inqrediyent çıxarıla bilən kimi işarələnə bilməz.");
            }

            if (!rule.IsDefault && !rule.IsAddableAsExtra)
            {
                throw new BusinessRuleException("İnqrediyent ya standart tərkibdə olmalı, ya da ekstra əlavə edilə bilən olmalıdır.");
            }

            if (rule.CustomExtraPrice is < 0)
            {
                throw new BusinessRuleException("Xüsusi ekstra qiymət mənfi ola bilməz.");
            }
        }

        var requestedIds = rules.Select(r => r.IngredientId).ToList();
        var existingCount = await ingredientRepository.Query()
            .CountAsync(i => requestedIds.Contains(i.Id), cancellationToken);

        if (existingCount != requestedIds.Count)
        {
            throw new NotFoundException("Məhsula bağlanmaq istənən inqrediyentlərdən biri və ya bir neçəsi tapılmadı.");
        }
    }

    private async Task SyncProductIngredientsAsync(
        Guid productId,
        IReadOnlyList<ProductIngredientRuleRequest> rules,
        CancellationToken cancellationToken)
    {
        var existingLinks = await productIngredientRepository.Query(asNoTracking: false)
            .Where(pi => pi.ProductId == productId)
            .ToListAsync(cancellationToken);

        var requestedByIngredientId = rules.ToDictionary(r => r.IngredientId);

        foreach (var existing in existingLinks)
        {
            if (requestedByIngredientId.TryGetValue(existing.IngredientId, out var updatedRule))
            {
                existing.IsDefault = updatedRule.IsDefault;
                existing.IsRemovable = updatedRule.IsRemovable;
                existing.IsAddableAsExtra = updatedRule.IsAddableAsExtra;
                existing.CustomExtraPrice = updatedRule.CustomExtraPrice;
                productIngredientRepository.Update(existing);
                requestedByIngredientId.Remove(existing.IngredientId);
            }
            else
            {
                productIngredientRepository.SoftDelete(existing);
            }
        }

        foreach (var newRule in requestedByIngredientId.Values)
        {
            await productIngredientRepository.AddAsync(new ProductIngredient
            {
                ProductId = productId,
                IngredientId = newRule.IngredientId,
                IsDefault = newRule.IsDefault,
                IsRemovable = newRule.IsRemovable,
                IsAddableAsExtra = newRule.IsAddableAsExtra,
                CustomExtraPrice = newRule.CustomExtraPrice
            }, cancellationToken);
        }
    }

    private static ProductResponse MapToResponse(Product product)
    {
        var ingredients = product.ProductIngredients
            .OrderByDescending(pi => pi.IsDefault)
            .ThenBy(pi => pi.Ingredient.Name)
            .Select(pi => new ProductIngredientResponse(
                pi.IngredientId,
                pi.Ingredient.Name,
                pi.IsDefault,
                pi.IsRemovable,
                pi.IsAddableAsExtra,
                pi.CustomExtraPrice ?? pi.Ingredient.ExtraPrice,
                pi.Ingredient.IsAvailable))
            .ToList();

        return new ProductResponse(
            product.Id,
            product.CategoryId,
            product.Category.Name,
            product.Name,
            product.Description,
            product.BasePrice,
            product.ImageUrl,
            product.IsAvailable,
            ingredients);
    }
}

