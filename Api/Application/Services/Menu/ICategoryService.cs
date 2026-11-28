namespace Api.Application.Services.Menu;

/// <summary>
/// Menyu kateqoriyalarının idarə olunması və siyahılanması üçün servis interfeysi.
/// </summary>
public interface ICategoryService
{
    /// <summary>Aktiv menyu kateqoriyalarını sıralı şəkildə qaytarır.</summary>
    Task<IReadOnlyList<CategoryResponse>> GetActiveAsync(CancellationToken cancellationToken = default);

    /// <summary>Identifikatora görə kateqoriyanı qaytarır.</summary>
    Task<CategoryResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Yeni kateqoriya yaradır.</summary>
    Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default);

    /// <summary>Mövcud kateqoriyanı yeniləyir.</summary>
    Task<CategoryResponse> UpdateAsync(Guid id, UpdateCategoryRequest request, CancellationToken cancellationToken = default);

    /// <summary>Kateqoriyanı yumşaq silmə ilə silir.</summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

