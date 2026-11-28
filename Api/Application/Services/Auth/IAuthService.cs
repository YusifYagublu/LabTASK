namespace Api.Application.Services.Auth;

/// <summary>
/// İstifadəçi qeydiyyatı, girişi və cari istifadəçi profili əməliyyatlarını təmin edən servis interfeysi.
/// </summary>
public interface IAuthService
{
    /// <summary>Yeni müştəri hesabı yaradır və JWT token qaytarır.</summary>
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);

    /// <summary>İstifadəçi məlumatlarını doğrulayır və JWT token qaytarır.</summary>
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    /// <summary>Cari autentifikasiya olunmuş istifadəçinin profil məlumatlarını gətirir.</summary>
    Task<UserProfileResponse> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default);
}

