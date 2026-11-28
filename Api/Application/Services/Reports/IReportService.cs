namespace Api.Application.Services.Reports;

/// <summary>
/// Admin üçün satış hesabatları və top məhsul statistikalarını hazırlayan servis interfeysi.
/// </summary>
public interface IReportService
{
    /// <summary>
    /// Verilmiş tarix aralığında yalnız <see cref="OrderStatus.Completed"/> statuslu sifarişlər əsasında satış hesabatını qaytarır.
    /// </summary>
    Task<SalesReportResponse> GetSalesReportAsync(
        SalesReportFilterRequest filter,
        CancellationToken cancellationToken = default);
}

