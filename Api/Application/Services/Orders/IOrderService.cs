namespace Api.Application.Services.Orders;

/// <summary>
/// Sifariş yaratma, filtrləmə, status keçidləri və ləğv əməliyyatlarını təmin edən servis interfeysi.
/// </summary>
public interface IOrderService
{
    /// <summary>Müştəri üçün yeni sifariş yaradır, qiymət snapshot-larını, endirimi və çatdırılma haqqını hesablayır.</summary>
    Task<OrderResponse> CreateAsync(Guid userId, CreateOrderRequest request, CancellationToken cancellationToken = default);

    /// <summary>Cari müştərinin öz sifarişlərini (istəyə bağlı status filtri ilə) qaytarır.</summary>
    Task<IReadOnlyList<OrderResponse>> GetMyOrdersAsync(
        Guid userId,
        OrderStatus? status = null,
        CancellationToken cancellationToken = default);

    /// <summary>Admin üçün bütün sifarişləri verilmiş filtrlərə əsasən qaytarır.</summary>
    Task<IReadOnlyList<OrderResponse>> GetAllAsync(OrderFilterRequest filter, CancellationToken cancellationToken = default);

    /// <summary>Identifikatora görə sifarişin detallarını qaytarır (Müştəri yalnız öz sifarişini görə bilər).</summary>
    Task<OrderResponse> GetByIdAsync(
        Guid orderId,
        Guid currentUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default);

    /// <summary>Admin tərəfindən sifarişin statusunu mərhələli şəkildə yeniləyir.</summary>
    Task<OrderResponse> UpdateStatusAsync(
        Guid orderId,
        OrderStatus newStatus,
        CancellationToken cancellationToken = default);

    /// <summary>Sifarişi ləğv edir (Müştəri yalnız öz Pending sifarişini, Admin isə tamamlanmamış sifarişləri ləğv edə bilər).</summary>
    Task<OrderResponse> CancelAsync(
        Guid orderId,
        Guid currentUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default);
}

