namespace Api.Application.Services.Menu;

/// <summary>
/// Menyu məhsullarının və onların inqrediyent fərdiləşdirmə qaydalarının idarə olunması üçün servis interfeysi.
/// </summary>
public interface IProductService
{
    /// <summary>Aktiv menyu məhsullarını (istəyə bağlı kateqoriya filtri ilə) qaytarır.</summary>
    Task<IReadOnlyList<ProductResponse>> GetAvailableAsync(Guid? categoryId = null, CancellationToken cancellationToken = default);

    /// <summary>Identifikatora görə məhsulun detallarını və inqrediyent qaydalarını qaytarır.</summary>
    Task<ProductResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Yeni məhsul və inqrediyent qaydalarını yaradır.</summary>
    Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default);

    /// <summary>Mövcud məhsulu və (göndərilibsə) inqrediyent qaydalarını yeniləyir.</summary>
    Task<ProductResponse> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken = default);

    /// <summary>Məhsulu və ona bağlı inqrediyent qaydalarını yumşaq silmə ilə silir.</summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

