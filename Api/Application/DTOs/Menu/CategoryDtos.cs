namespace Api.Application.DTOs.Menu;

/// <summary>
/// Yeni menyu kateqoriyası yaratmaq üçün sorğu modeli.
/// </summary>
public record CreateCategoryRequest
{
    /// <summary>Kateqoriyanın unikal adı.</summary>
    [Required(ErrorMessage = "Kateqoriya adı tələb olunur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Kateqoriya adı 2-100 simvol arasında olmalıdır.")]
    public string Name { get; init; } = string.Empty;

    /// <summary>Kateqoriya haqqında qısa təsvir.</summary>
    [MaxLength(500, ErrorMessage = "Təsvir 500 simvoldan uzun ola bilməz.")]
    public string? Description { get; init; }

    /// <summary>Menyuda göstərilmə ardıcıllığı.</summary>
    [Range(0, int.MaxValue, ErrorMessage = "Göstərilmə sırası mənfi ola bilməz.")]
    public int DisplayOrder { get; init; }

    /// <summary>Kateqoriyanın aktiv olub-olmadığı.</summary>
    public bool IsActive { get; init; } = true;
}

/// <summary>
/// Mövcud menyu kateqoriyasını yeniləmək üçün sorğu modeli.
/// </summary>
public record UpdateCategoryRequest
{
    /// <summary>Kateqoriyanın unikal adı.</summary>
    [Required(ErrorMessage = "Kateqoriya adı tələb olunur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Kateqoriya adı 2-100 simvol arasında olmalıdır.")]
    public string Name { get; init; } = string.Empty;

    /// <summary>Kateqoriya haqqında qısa təsvir.</summary>
    [MaxLength(500, ErrorMessage = "Təsvir 500 simvoldan uzun ola bilməz.")]
    public string? Description { get; init; }

    /// <summary>Menyuda göstərilmə ardıcıllığı.</summary>
    [Range(0, int.MaxValue, ErrorMessage = "Göstərilmə sırası mənfi ola bilməz.")]
    public int DisplayOrder { get; init; }

    /// <summary>Kateqoriyanın aktiv olub-olmadığı.</summary>
    public bool IsActive { get; init; } = true;
}

/// <summary>
/// Kateqoriya məlumatlarını qaytaran cavab modeli.
/// </summary>
public record CategoryResponse(
    Guid Id,
    string Name,
    string? Description,
    int DisplayOrder,
    bool IsActive);

