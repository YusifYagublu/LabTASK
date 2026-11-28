namespace Api.Controllers;

/// <summary>
/// Admin üçün satış və məhsul hesabatlarını təqdim edən kontroller.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = nameof(UserRole.Admin))]
public class ReportsController(IReportService reportService) : ControllerBase
{
    /// <summary>
    /// Tarix aralığına görə yalnız tamamlanmış (Completed) sifarişlər üzrə ümumi gəlir və ilk 5 məhsul hesabatını qaytarır.
    /// </summary>
    [HttpGet("sales")]
    [ProducesResponseType(typeof(ApiResponse<SalesReportResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<SalesReportResponse>>> GetSalesReport(
        [FromQuery] SalesReportFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var report = await reportService.GetSalesReportAsync(filter, cancellationToken);
        return Ok(ApiResponse<SalesReportResponse>.SuccessResponse(report));
    }
}

