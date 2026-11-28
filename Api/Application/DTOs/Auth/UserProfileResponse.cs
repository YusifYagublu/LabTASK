namespace Api.Application.DTOs.Auth;

/// <summary>
/// İstifadəçinin profil məlumatlarını təmsil edən cavab modeli.
/// </summary>
public record UserProfileResponse(
    Guid Id,
    string Username,
    string Email,
    string FullName,
    string Role,
    DateTime CreatedAtUtc);

