namespace Api.Application.DTOs.Auth;

/// <summary>
/// Sistemə giriş üçün sorğu modeli.
/// </summary>
public record LoginRequest
{
    /// <summary>İstifadəçi adı və ya elektron poçt ünvanı.</summary>
    [Required(ErrorMessage = "İstifadəçi adı və ya e-poçt tələb olunur.")]
    [MaxLength(150)]
    public string EmailOrUsername { get; init; } = string.Empty;

    /// <summary>Hesab şifrəsi.</summary>
    [Required(ErrorMessage = "Şifrə tələb olunur.")]
    public string Password { get; init; } = string.Empty;
}

