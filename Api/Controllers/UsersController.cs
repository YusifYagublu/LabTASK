namespace Api.Controllers;

/// <summary>
/// Autentifikasiya olunmuş istifadəçi profili əməliyyatlarını təmin edən kontroller.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController(IAuthService authService) : ControllerBase
{
    /// <summary>
    /// Cari autentifikasiya olunmuş istifadəçinin profil məlumatlarını qaytarır.
    /// </summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<UserProfileResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<UserProfileResponse>>> GetMe(CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("İstifadəçi identifikatoru etibarsızdır.");
        }

        var profile = await authService.GetCurrentUserAsync(userId, cancellationToken);
        return Ok(ApiResponse<UserProfileResponse>.SuccessResponse(profile));
    }
}

