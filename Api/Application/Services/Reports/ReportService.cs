namespace Api.Application.Services.Reports;

/// <summary>
/// <see cref="IReportService"/> interfeysinin biznes məntiqi implementasiyası.
/// </summary>
public class ReportService(
    IGenericRepository<Order> orderRepository,
    IGenericRepository<OrderItem> orderItemRepository) : IReportService
{
    private const int TopProductsLimit = 5;

    /// <inheritdoc />
    public async Task<SalesReportResponse> GetSalesReportAsync(
        SalesReportFilterRequest filter,
        CancellationToken cancellationToken = default)
    {
        if (filter.FromUtc.HasValue && filter.ToUtc.HasValue && filter.FromUtc.Value > filter.ToUtc.Value)
        {
            throw new BusinessRuleException("Başlanğıc tarix bitiş tarixdən böyük ola bilməz.");
        }

        var completedOrdersQuery = orderRepository.Query()
            .Where(o => o.Status == OrderStatus.Completed);

        if (filter.FromUtc.HasValue)
        {
            completedOrdersQuery = completedOrdersQuery.Where(o => o.CreatedAtUtc >= filter.FromUtc.Value);
        }

        if (filter.ToUtc.HasValue)
        {
            completedOrdersQuery = completedOrdersQuery.Where(o => o.CreatedAtUtc <= filter.ToUtc.Value);
        }

        var summary = await completedOrdersQuery
            .GroupBy(_ => 1)
            .Select(g => new
            {
                TotalCompletedOrders = g.Count(),
                TotalRevenue = g.Sum(o => o.TotalAmount),
                TotalDiscounts = g.Sum(o => o.DiscountAmount),
                TotalDeliveryFees = g.Sum(o => o.DeliveryFee)
            })
            .FirstOrDefaultAsync(cancellationToken);

        var topProductsQuery = orderItemRepository.Query()
            .Where(oi => oi.Order.Status == OrderStatus.Completed);

        if (filter.FromUtc.HasValue)
        {
            topProductsQuery = topProductsQuery.Where(oi => oi.Order.CreatedAtUtc >= filter.FromUtc.Value);
        }

        if (filter.ToUtc.HasValue)
        {
            topProductsQuery = topProductsQuery.Where(oi => oi.Order.CreatedAtUtc <= filter.ToUtc.Value);
        }

        var topProducts = await topProductsQuery
            .GroupBy(oi => new { oi.ProductId, oi.ProductNameSnapshot })
            .Select(g => new TopSellingProductResponse(
                g.Key.ProductId,
                g.Key.ProductNameSnapshot,
                g.Sum(oi => oi.Quantity),
                g.Sum(oi => oi.LineTotal)))
            .OrderByDescending(p => p.TotalQuantitySold)
            .ThenByDescending(p => p.TotalRevenue)
            .Take(TopProductsLimit)
            .ToListAsync(cancellationToken);

        return new SalesReportResponse(
            filter.FromUtc,
            filter.ToUtc,
            summary?.TotalCompletedOrders ?? 0,
            summary?.TotalRevenue ?? 0m,
            summary?.TotalDiscounts ?? 0m,
            summary?.TotalDeliveryFees ?? 0m,
            topProducts);
    }
}

