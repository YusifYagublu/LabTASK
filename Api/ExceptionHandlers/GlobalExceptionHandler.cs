namespace Api.ExceptionHandlers;

/// <summary>
/// Tətbiq daxilində baş verən bütün istisnaları tutub <see cref="ApiResponse{T}"/> formatında qaytaran qlobal xəta idarəedicisi.
/// </summary>
public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    /// <summary>
    /// İstisnanı müvafiq HTTP status koduna çevirir və JSON formatında standart cavab qaytarır.
    /// </summary>
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, message) = exception switch
        {
            NotFoundException notFound => (StatusCodes.Status404NotFound, notFound.Message),
            BusinessRuleException businessRule => (StatusCodes.Status400BadRequest, businessRule.Message),
            UnauthorizedAccessException unauthorized => (StatusCodes.Status401Unauthorized, unauthorized.Message),
            _ => (StatusCodes.Status500InternalServerError, "Daxili server xətası baş verdi.")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Gözlənilməz server xətası baş verdi: {Message}", exception.Message);
        }
        else
        {
            logger.LogWarning("Biznes/Sorğu xətası ({StatusCode}): {Message}", statusCode, exception.Message);
        }

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(
            ApiResponse<object>.FailureResponse(message),
            cancellationToken);

        return true;
    }
}

