namespace Api.Application.DTOs.Orders;

/// <summary>
/// Sifariş sətri daxilində məhsul seçimi və inqrediyent fərdiləşdirməsi üçün sorğu modeli.
/// </summary>
public record CreateOrderItemRequest
{
    /// <summary>Sifariş edilən məhsulun identifikatoru.</summary>
    [Required(ErrorMessage = "Məhsul identifikatoru tələb olunur.")]
    public Guid ProductId { get; init; }

    /// <summary>Məhsulun ədəd sayı (minimum 1).</summary>
    [Range(1, 100, ErrorMessage = "Məhsul sayı 1 ilə 100 arasında olmalıdır.")]
    public int Quantity { get; init; } = 1;

    /// <summary>Standart tərkibdən çıxarılacaq inqrediyentlərin identifikatorları.</summary>
    public IReadOnlyList<Guid> RemovedIngredientIds { get; init; } = [];

    /// <summary>Məhsula ekstra olaraq əlavə ediləcək inqrediyentlərin identifikatorları.</summary>
    public IReadOnlyList<Guid> AddedIngredientIds { get; init; } = [];
}

/// <summary>
/// Yeni sifariş yaratmaq üçün sorğu modeli.
/// </summary>
public record CreateOrderRequest
{
    /// <summary>Sifariş növü (DineIn, Takeaway, Delivery).</summary>
    [Required(ErrorMessage = "Sifariş növü tələb olunur.")]
    [EnumDataType(typeof(OrderType), ErrorMessage = "Etibarsız sifariş növü.")]
    public OrderType OrderType { get; init; }

    /// <summary>Çatdırılma ünvanı (Delivery sifarişləri üçün məcburidir).</summary>
    [MaxLength(500, ErrorMessage = "Çatdırılma ünvanı 500 simvoldan uzun ola bilməz.")]
    public string? DeliveryAddress { get; init; }

    /// <summary>Sifarişlə bağlı əlavə qeydlər.</summary>
    [MaxLength(500, ErrorMessage = "Qeyd 500 simvoldan uzun ola bilməz.")]
    public string? Notes { get; init; }

    /// <summary>Sifarişə daxil olan məhsul sətirləri.</summary>
    [Required(ErrorMessage = "Sifarişdə ən azı bir məhsul olmalıdır.")]
    [MinLength(1, ErrorMessage = "Sifarişdə ən azı bir məhsul olmalıdır.")]
    public IReadOnlyList<CreateOrderItemRequest> Items { get; init; } = [];
}

/// <summary>
/// Sifarişlərin filtrlənməsi üçün sorğu parametrləri.
/// </summary>
public record OrderFilterRequest
{
    /// <summary>Statusa görə filtr.</summary>
    public OrderStatus? Status { get; init; }

    /// <summary>Sifariş növünə görə filtr.</summary>
    public OrderType? OrderType { get; init; }

    /// <summary>Müştəri identifikatoruna görə filtr (Admin üçün).</summary>
    public Guid? UserId { get; init; }

    /// <summary>Başlanğıc tarix (UTC).</summary>
    public DateTime? FromUtc { get; init; }

    /// <summary>Bitiş tarix (UTC).</summary>
    public DateTime? ToUtc { get; init; }
}

/// <summary>
/// Admin tərəfindən sifariş statusunun yenilənməsi üçün sorğu modeli.
/// </summary>
public record UpdateOrderStatusRequest
{
    /// <summary>Təyin ediləcək yeni sifariş statusu.</summary>
    [Required(ErrorMessage = "Yeni status tələb olunur.")]
    [EnumDataType(typeof(OrderStatus), ErrorMessage = "Etibarsız sifariş statusu.")]
    public OrderStatus NewStatus { get; init; }
}

/// <summary>
/// Sifariş sətrindəki inqrediyent fərdiləşdirməsinin snapshot cavab modeli.
/// </summary>
public record OrderItemIngredientResponse(
    Guid IngredientId,
    string IngredientName,
    bool IsAdded,
    decimal ExtraPrice);

/// <summary>
/// Sifariş sətrinin detallı cavab modeli.
/// </summary>
public record OrderItemResponse(
    Guid Id,
    Guid ProductId,
    string ProductName,
    decimal UnitBasePrice,
    decimal UnitCustomizationPrice,
    decimal UnitFinalPrice,
    int Quantity,
    decimal LineTotal,
    IReadOnlyList<OrderItemIngredientResponse> Customizations);

/// <summary>
/// Sifarişin tam detallı cavab modeli.
/// </summary>
public record OrderResponse(
    Guid Id,
    string OrderNumber,
    Guid UserId,
    string CustomerName,
    OrderType OrderType,
    OrderStatus Status,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal DeliveryFee,
    decimal TotalAmount,
    string? DeliveryAddress,
    string? Notes,
    DateTime CreatedAtUtc,
    IReadOnlyList<OrderItemResponse> Items);

