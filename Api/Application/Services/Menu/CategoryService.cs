namespace Api.Application.Services.Menu;

/// <summary>
/// <see cref="ICategoryService"/> interfeysinin biznes məntiqi implementasiyası.
/// </summary>
public class CategoryService(
    IGenericRepository<Category> categoryRepository,
    IGenericRepository<Product> productRepository) : ICategoryService
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<CategoryResponse>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return await categoryRepository.Query()
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .Select(c => new CategoryResponse(c.Id, c.Name, c.Description, c.DisplayOrder, c.IsActive))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<CategoryResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await categoryRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Kateqoriya tapılmadı.");

        return MapToResponse(category);
    }

    /// <inheritdoc />
    public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedName = request.Name.Trim();
        var exists = await categoryRepository.AnyAsync(
            c => c.Name.ToLower() == normalizedName.ToLower(),
            cancellationToken);

        if (exists)
        {
            throw new BusinessRuleException("Bu adda kateqoriya artıq mövcuddur.");
        }

        var category = new Category
        {
            Name = normalizedName,
            Description = request.Description?.Trim(),
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive
        };

        await categoryRepository.AddAsync(category, cancellationToken);
        await categoryRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(category);
    }

    /// <inheritdoc />
    public async Task<CategoryResponse> UpdateAsync(Guid id, UpdateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var category = await categoryRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Kateqoriya tapılmadı.");

        var normalizedName = request.Name.Trim();
        var duplicate = await categoryRepository.AnyAsync(
            c => c.Id != id && c.Name.ToLower() == normalizedName.ToLower(),
            cancellationToken);

        if (duplicate)
        {
            throw new BusinessRuleException("Bu adda başqa kateqoriya artıq mövcuddur.");
        }

        category.Name = normalizedName;
        category.Description = request.Description?.Trim();
        category.DisplayOrder = request.DisplayOrder;
        category.IsActive = request.IsActive;

        categoryRepository.Update(category);
        await categoryRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(category);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await categoryRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Kateqoriya tapılmadı.");

        var hasProducts = await productRepository.AnyAsync(p => p.CategoryId == id, cancellationToken);
        if (hasProducts)
        {
            throw new BusinessRuleException("Bu kateqoriyaya bağlı məhsullar olduğu üçün silinə bilməz.");
        }

        categoryRepository.SoftDelete(category);
        await categoryRepository.SaveChangesAsync(cancellationToken);
    }

    private static CategoryResponse MapToResponse(Category category)
        => new(category.Id, category.Name, category.Description, category.DisplayOrder, category.IsActive);
}

