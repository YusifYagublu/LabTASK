namespace Api.Infrastructure.Settings;

/// <summary>
/// <c>appsettings.json</c> faylından oxunan JWT autentifikasiya konfiqurasiya parametrləri.
/// </summary>
public class JwtSettings
{
    /// <summary>Konfiqurasiya bölməsinin adı.</summary>
    public const string SectionName = "JwtSettings";

    /// <summary>Token imzalamaq üçün gizli açar (ən azı 32 simvol).</summary>
    [Required(ErrorMessage = "JwtSettings:SecretKey tələb olunur.")]
    [MinLength(32, ErrorMessage = "JwtSettings:SecretKey ən azı 32 simvol olmalıdır.")]
    public string SecretKey { get; set; } = string.Empty;

    /// <summary>Tokeni yaradan tərəf (Issuer).</summary>
    [Required(ErrorMessage = "JwtSettings:Issuer tələb olunur.")]
    public string Issuer { get; set; } = string.Empty;

    /// <summary>Tokenin hədəf auditoriyası (Audience).</summary>
    [Required(ErrorMessage = "JwtSettings:Audience tələb olunur.")]
    public string Audience { get; set; } = string.Empty;

    /// <summary>Tokenin etibarlılıq müddəti (dəqiqə ilə).</summary>
    [Range(1, 43200, ErrorMessage = "JwtSettings:ExpirationMinutes 1-43200 arasında olmalıdır.")]
    public int ExpirationMinutes { get; set; } = 60;
}
