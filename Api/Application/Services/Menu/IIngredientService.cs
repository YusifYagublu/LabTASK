namespace Api.Application.Services.Menu;

/// <summary>
/// İnqrediyentlərin idarə olunması və siyahılanması üçün servis interfeysi.
/// </summary>
public interface IIngredientService
{
    /// <summary>Mövcud (aktiv) inqrediyentləri əlifba sırası ilə qaytarır.</summary>
    Task<IReadOnlyList<IngredientResponse>> GetAvailableAsync(CancellationToken cancellationToken = default);

    /// <summary>Identifikatora görə inqrediyenti qaytarır.</summary>
    Task<IngredientResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Yeni inqrediyent yaradır.</summary>
    Task<IngredientResponse> CreateAsync(CreateIngredientRequest request, CancellationToken cancellationToken = default);

    /// <summary>Mövcud inqrediyenti yeniləyir.</summary>
    Task<IngredientResponse> UpdateAsync(Guid id, UpdateIngredientRequest request, CancellationToken cancellationToken = default);

    /// <summary>İnqrediyenti yumşaq silmə ilə silir.</summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

