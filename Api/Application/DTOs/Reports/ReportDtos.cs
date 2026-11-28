namespace Api.Application.DTOs.Reports;

/// <summary>
/// Satış hesabatı üçün tarix aralığı filtr modeli.
/// </summary>
public record SalesReportFilterRequest
{
    /// <summary>Hesabatın başlanğıc tarixi (UTC).</summary>
    public DateTime? FromUtc { get; init; }

    /// <summary>Hesabatın bitiş tarixi (UTC).</summary>
    public DateTime? ToUtc { get; init; }
}

/// <summary>
/// Ən çox satılan məhsul statistikasını təmsil edən cavab modeli.
/// </summary>
public record TopSellingProductResponse(
    Guid ProductId,
    string ProductName,
    int TotalQuantitySold,
    decimal TotalRevenue);

/// <summary>
/// Tamamlanmış sifarişlər üzrə ümumi satış hesabatı cavab modeli.
/// </summary>
public record SalesReportResponse(
    DateTime? FromUtc,
    DateTime? ToUtc,
    int TotalCompletedOrders,
    decimal TotalRevenue,
    decimal TotalDiscounts,
    decimal TotalDeliveryFees,
    IReadOnlyList<TopSellingProductResponse> TopProducts);

