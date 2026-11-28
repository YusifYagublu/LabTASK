namespace Api.Application.DTOs.Auth;

/// <summary>
/// Yeni müştəri qeydiyyatı üçün sorğu modeli.
/// </summary>
public record RegisterRequest
{
    /// <summary>Unikal istifadəçi adı (3-50 simvol).</summary>
    [Required(ErrorMessage = "İstifadəçi adı tələb olunur.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "İstifadəçi adı 3-50 simvol arasında olmalıdır.")]
    public string Username { get; init; } = string.Empty;

    /// <summary>Unikal elektron poçt ünvanı.</summary>
    [Required(ErrorMessage = "E-poçt ünvanı tələb olunur.")]
    [EmailAddress(ErrorMessage = "Düzgün e-poçt ünvanı daxil edin.")]
    [MaxLength(150, ErrorMessage = "E-poçt ünvanı 150 simvoldan uzun ola bilməz.")]
    public string Email { get; init; } = string.Empty;

    /// <summary>Hesab şifrəsi (minimum 6 simvol).</summary>
    [Required(ErrorMessage = "Şifrə tələb olunur.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifrə ən azı 6 simvoldan ibarət olmalıdır.")]
    public string Password { get; init; } = string.Empty;

    /// <summary>İstifadəçinin tam adı.</summary>
    [Required(ErrorMessage = "Tam ad tələb olunur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Tam ad 2-100 simvol arasında olmalıdır.")]
    public string FullName { get; init; } = string.Empty;
}

