namespace Api.Infrastructure.Security;

/// <summary>
/// Şifrələrin təhlükəsiz şəkildə hash-lənməsi və doğrulanması üçün interfeys.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>Açıq mətn şifrəsini hash-ləyir.</summary>
    string HashPassword(string password);

    /// <summary>Açıq mətn şifrəsinin saxlanılan hash ilə uyğunluğunu yoxlayır.</summary>
    bool VerifyPassword(string password, string passwordHash);
}

