namespace Api.Application.DTOs.Auth;

/// <summary>
/// Uğurlu qeydiyyat və ya giriş əməliyyatından sonra qaytarılan JWT token və istifadəçi məlumatları.
/// </summary>
public record AuthResponse(
    string Token,
    DateTime ExpiresAtUtc,
    UserProfileResponse User);

