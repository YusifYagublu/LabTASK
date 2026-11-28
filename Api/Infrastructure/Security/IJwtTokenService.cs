namespace Api.Infrastructure.Security;

/// <summary>
/// İstifadəçi üçün JWT Bearer giriş tokeni yaradan servis interfeysi.
/// </summary>
public interface IJwtTokenService
{
    /// <summary>Verilmiş istifadəçi məlumatları əsasında imzalanmış JWT tokeni yaradır.</summary>
    string GenerateToken(User user);
}

