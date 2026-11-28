namespace Api.Application.DTOs.Menu;

/// <summary>
/// Yeni inqrediyent yaratmaq üçün sorğu modeli.
/// </summary>
public record CreateIngredientRequest
{
    /// <summary>İnqrediyentin unikal adı.</summary>
    [Required(ErrorMessage = "İnqrediyent adı tələb olunur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "İnqrediyent adı 2-100 simvol arasında olmalıdır.")]
    public string Name { get; init; } = string.Empty;

    /// <summary>Ekstra əlavə edildikdə tətbiq olunan standart qiymət.</summary>
    [Range(0, 100000, ErrorMessage = "Ekstra qiymət mənfi ola bilməz.")]
    public decimal ExtraPrice { get; init; }

    /// <summary>İnqrediyentin mövcud olub-olmadığı.</summary>
    public bool IsAvailable { get; init; } = true;
}

/// <summary>
/// Mövcud inqrediyenti yeniləmək üçün sorğu modeli.
/// </summary>
public record UpdateIngredientRequest
{
    /// <summary>İnqrediyentin unikal adı.</summary>
    [Required(ErrorMessage = "İnqrediyent adı tələb olunur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "İnqrediyent adı 2-100 simvol arasında olmalıdır.")]
    public string Name { get; init; } = string.Empty;

    /// <summary>Ekstra əlavə edildikdə tətbiq olunan standart qiymət.</summary>
    [Range(0, 100000, ErrorMessage = "Ekstra qiymət mənfi ola bilməz.")]
    public decimal ExtraPrice { get; init; }

    /// <summary>İnqrediyentin mövcud olub-olmadığı.</summary>
    public bool IsAvailable { get; init; } = true;
}

/// <summary>
/// İnqrediyent məlumatlarını qaytaran cavab modeli.
/// </summary>
public record IngredientResponse(
    Guid Id,
    string Name,
    decimal ExtraPrice,
    bool IsAvailable);

