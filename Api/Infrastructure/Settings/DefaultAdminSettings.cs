namespace Api.Infrastructure.Settings;

/// <summary>
/// Sistem ilk dəfə işə düşərkən yaradılacaq standart Admin hesabının konfiqurasiya parametrləri.
/// </summary>
public class DefaultAdminSettings
{
    /// <summary>Konfiqurasiya bölməsinin adı.</summary>
    public const string SectionName = "DefaultAdmin";

    /// <summary>İlkin Admin istifadəçi adı.</summary>
    [Required(ErrorMessage = "DefaultAdmin:Username tələb olunur.")]
    [MinLength(3, ErrorMessage = "DefaultAdmin:Username ən azı 3 simvol olmalıdır.")]
    public string Username { get; set; } = string.Empty;

    /// <summary>İlkin Admin elektron poçt ünvanı.</summary>
    [Required(ErrorMessage = "DefaultAdmin:Email tələb olunur.")]
    [EmailAddress(ErrorMessage = "DefaultAdmin:Email düzgün e-poçt formatında olmalıdır.")]
    public string Email { get; set; } = string.Empty;

    /// <summary>İlkin Admin şifrəsi.</summary>
    [Required(ErrorMessage = "DefaultAdmin:Password tələb olunur.")]
    [MinLength(6, ErrorMessage = "DefaultAdmin:Password ən azı 6 simvol olmalıdır.")]
    public string Password { get; set; } = string.Empty;

    /// <summary>İlkin Admin tam adı.</summary>
    [Required(ErrorMessage = "DefaultAdmin:FullName tələb olunur.")]
    public string FullName { get; set; } = string.Empty;
}
