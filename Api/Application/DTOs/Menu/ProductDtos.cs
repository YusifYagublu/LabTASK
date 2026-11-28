namespace Api.Application.DTOs.Menu;

/// <summary>
/// Məhsula bağlı inqrediyentin fərdiləşdirmə qaydasını təyin edən sorğu modeli.
/// </summary>
public record ProductIngredientRuleRequest
{
    /// <summary>İnqrediyentin identifikatoru.</summary>
    [Required(ErrorMessage = "İnqrediyent identifikatoru tələb olunur.")]
    public Guid IngredientId { get; init; }

    /// <summary>Məhsulun standart tərkibində olub-olmadığı.</summary>
    public bool IsDefault { get; init; }

    /// <summary>Standart tərkibdən çıxarıla bilib-bilməyəcəyi.</summary>
    public bool IsRemovable { get; init; }

    /// <summary>Ekstra olaraq əlavə edilə bilib-bilməyəcəyi.</summary>
    public bool IsAddableAsExtra { get; init; }

    /// <summary>Məhsula özəl ekstra qiymət (boş buraxılarsa inqrediyentin standart qiyməti götürülür).</summary>
    [Range(0, 100000, ErrorMessage = "Xüsusi ekstra qiymət mənfi ola bilməz.")]
    public decimal? CustomExtraPrice { get; init; }
}

/// <summary>
/// Yeni məhsul yaratmaq üçün sorğu modeli.
/// </summary>
public record CreateProductRequest
{
    /// <summary>Aid olduğu kateqoriyanın identifikatoru.</summary>
    [Required(ErrorMessage = "Kateqoriya identifikatoru tələb olunur.")]
    public Guid CategoryId { get; init; }

    /// <summary>Məhsulun adı.</summary>
    [Required(ErrorMessage = "Məhsul adı tələb olunur.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Məhsul adı 2-150 simvol arasında olmalıdır.")]
    public string Name { get; init; } = string.Empty;

    /// <summary>Məhsul haqqında təsvir.</summary>
    [MaxLength(1000, ErrorMessage = "Təsvir 1000 simvoldan uzun ola bilməz.")]
    public string? Description { get; init; }

    /// <summary>Məhsulun baza qiyməti.</summary>
    [Range(0, 100000, ErrorMessage = "Baza qiyməti mənfi ola bilməz.")]
    public decimal BasePrice { get; init; }

    /// <summary>Məhsulun şəkil URL-i.</summary>
    [MaxLength(500, ErrorMessage = "Şəkil URL-i 500 simvoldan uzun ola bilməz.")]
    public string? ImageUrl { get; init; }

    /// <summary>Məhsulun sifariş üçün mövcud olub-olmadığı.</summary>
    public bool IsAvailable { get; init; } = true;

    /// <summary>Məhsula bağlı inqrediyent qaydaları.</summary>
    public IReadOnlyList<ProductIngredientRuleRequest> Ingredients { get; init; } = [];
}

/// <summary>
/// Mövcud məhsulu yeniləmək üçün sorğu modeli.
/// </summary>
public record UpdateProductRequest
{
    /// <summary>Aid olduğu kateqoriyanın identifikatoru.</summary>
    [Required(ErrorMessage = "Kateqoriya identifikatoru tələb olunur.")]
    public Guid CategoryId { get; init; }

    /// <summary>Məhsulun adı.</summary>
    [Required(ErrorMessage = "Məhsul adı tələb olunur.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Məhsul adı 2-150 simvol arasında olmalıdır.")]
    public string Name { get; init; } = string.Empty;

    /// <summary>Məhsul haqqında təsvir.</summary>
    [MaxLength(1000, ErrorMessage = "Təsvir 1000 simvoldan uzun ola bilməz.")]
    public string? Description { get; init; }

    /// <summary>Məhsulun baza qiyməti.</summary>
    [Range(0, 100000, ErrorMessage = "Baza qiyməti mənfi ola bilməz.")]
    public decimal BasePrice { get; init; }

    /// <summary>Məhsulun şəkil URL-i.</summary>
    [MaxLength(500, ErrorMessage = "Şəkil URL-i 500 simvoldan uzun ola bilməz.")]
    public string? ImageUrl { get; init; }

    /// <summary>Məhsulun sifariş üçün mövcud olub-olmadığı.</summary>
    public bool IsAvailable { get; init; } = true;

    /// <summary>Məhsula bağlı yenilənmiş inqrediyent qaydaları (null olarsa mövcud qaydalar saxlanılır).</summary>
    public IReadOnlyList<ProductIngredientRuleRequest>? Ingredients { get; init; }
}

/// <summary>
/// Məhsula bağlı inqrediyent qaydasını qaytaran cavab modeli.
/// </summary>
public record ProductIngredientResponse(
    Guid IngredientId,
    string IngredientName,
    bool IsDefault,
    bool IsRemovable,
    bool IsAddableAsExtra,
    decimal EffectiveExtraPrice,
    bool IsIngredientAvailable);

/// <summary>
/// Məhsul məlumatlarını və fərdiləşdirilə bilən inqrediyentlərini qaytaran cavab modeli.
/// </summary>
public record ProductResponse(
    Guid Id,
    Guid CategoryId,
    string CategoryName,
    string Name,
    string? Description,
    decimal BasePrice,
    string? ImageUrl,
    bool IsAvailable,
    IReadOnlyList<ProductIngredientResponse> Ingredients);

