namespace Api.Application.Services.Menu;

/// <summary>
/// <see cref="IIngredientService"/> interfeysinin biznes məntiqi implementasiyası.
/// </summary>
public class IngredientService(
    IGenericRepository<Ingredient> ingredientRepository,
    IGenericRepository<ProductIngredient> productIngredientRepository) : IIngredientService
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<IngredientResponse>> GetAvailableAsync(CancellationToken cancellationToken = default)
    {
        return await ingredientRepository.Query()
            .Where(i => i.IsAvailable)
            .OrderBy(i => i.Name)
            .Select(i => new IngredientResponse(i.Id, i.Name, i.ExtraPrice, i.IsAvailable))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IngredientResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ingredient = await ingredientRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("İnqrediyent tapılmadı.");

        return MapToResponse(ingredient);
    }

    /// <inheritdoc />
    public async Task<IngredientResponse> CreateAsync(CreateIngredientRequest request, CancellationToken cancellationToken = default)
    {
        if (request.ExtraPrice < 0)
        {
            throw new BusinessRuleException("İnqrediyentin ekstra qiyməti mənfi ola bilməz.");
        }

        var normalizedName = request.Name.Trim();
        var exists = await ingredientRepository.AnyAsync(
            i => i.Name.ToLower() == normalizedName.ToLower(),
            cancellationToken);

        if (exists)
        {
            throw new BusinessRuleException("Bu adda inqrediyent artıq mövcuddur.");
        }

        var ingredient = new Ingredient
        {
            Name = normalizedName,
            ExtraPrice = request.ExtraPrice,
            IsAvailable = request.IsAvailable
        };

        await ingredientRepository.AddAsync(ingredient, cancellationToken);
        await ingredientRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(ingredient);
    }

    /// <inheritdoc />
    public async Task<IngredientResponse> UpdateAsync(Guid id, UpdateIngredientRequest request, CancellationToken cancellationToken = default)
    {
        if (request.ExtraPrice < 0)
        {
            throw new BusinessRuleException("İnqrediyentin ekstra qiyməti mənfi ola bilməz.");
        }

        var ingredient = await ingredientRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("İnqrediyent tapılmadı.");

        var normalizedName = request.Name.Trim();
        var duplicate = await ingredientRepository.AnyAsync(
            i => i.Id != id && i.Name.ToLower() == normalizedName.ToLower(),
            cancellationToken);

        if (duplicate)
        {
            throw new BusinessRuleException("Bu adda başqa inqrediyent artıq mövcuddur.");
        }

        ingredient.Name = normalizedName;
        ingredient.ExtraPrice = request.ExtraPrice;
        ingredient.IsAvailable = request.IsAvailable;

        ingredientRepository.Update(ingredient);
        await ingredientRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(ingredient);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ingredient = await ingredientRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("İnqrediyent tapılmadı.");

        var isUsedInProducts = await productIngredientRepository.AnyAsync(
            pi => pi.IngredientId == id,
            cancellationToken);

        if (isUsedInProducts)
        {
            throw new BusinessRuleException("Bu inqrediyent məhsullara bağlı olduğu üçün silinə bilməz.");
        }

        ingredientRepository.SoftDelete(ingredient);
        await ingredientRepository.SaveChangesAsync(cancellationToken);
    }

    private static IngredientResponse MapToResponse(Ingredient ingredient)
        => new(ingredient.Id, ingredient.Name, ingredient.ExtraPrice, ingredient.IsAvailable);
}

