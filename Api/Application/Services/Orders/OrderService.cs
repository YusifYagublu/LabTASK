namespace Api.Application.Services.Orders;

/// <summary>
/// <see cref="IOrderService"/> interfeysinin biznes məntiqi implementasiyası.
/// </summary>
public class OrderService(
    IGenericRepository<Order> orderRepository,
    IGenericRepository<Product> productRepository,
    IGenericRepository<User> userRepository) : IOrderService
{
    private const decimal StandardDiscountThreshold = 30m;
    private const decimal StandardDiscountRate = 0.10m;
    private const decimal HighDiscountThreshold = 50m;
    private const decimal HighDiscountRate = 0.15m;
    private const decimal DeliveryFeeAmount = 3.00m;

    /// <inheritdoc />
    public async Task<OrderResponse> CreateAsync(
        Guid userId,
        CreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        var userExists = await userRepository.AnyAsync(u => u.Id == userId, cancellationToken);
        if (!userExists)
        {
            throw new NotFoundException("İstifadəçi tapılmadı.");
        }

        if (request.OrderType == OrderType.Delivery && string.IsNullOrWhiteSpace(request.DeliveryAddress))
        {
            throw new BusinessRuleException("Çatdırılma (Delivery) sifarişləri üçün ünvan daxil edilməlidir.");
        }

        if (request.Items.Count == 0)
        {
            throw new BusinessRuleException("Sifarişdə ən azı bir məhsul olmalıdır.");
        }

        var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await productRepository.Query()
            .Include(p => p.Category)
            .Include(p => p.ProductIngredients)
                .ThenInclude(pi => pi.Ingredient)
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        var order = new Order
        {
            OrderNumber = GenerateOrderNumber(),
            UserId = userId,
            OrderType = request.OrderType,
            Status = OrderStatus.Pending,
            DeliveryAddress = request.OrderType == OrderType.Delivery ? request.DeliveryAddress?.Trim() : null,
            Notes = request.Notes?.Trim()
        };

        decimal subtotal = 0m;

        foreach (var itemRequest in request.Items)
        {
            if (itemRequest.Quantity < 1)
            {
                throw new BusinessRuleException("Məhsul sayı ən azı 1 olmalıdır.");
            }

            if (!products.TryGetValue(itemRequest.ProductId, out var product))
            {
                throw new NotFoundException($"Məhsul tapılmadı (Id: {itemRequest.ProductId}).");
            }

            if (!product.IsAvailable || !product.Category.IsActive)
            {
                throw new BusinessRuleException($"'{product.Name}' məhsulu hazırda sifariş üçün mövcud deyil.");
            }

            var (customizations, unitCustomizationPrice) = BuildItemCustomizations(product, itemRequest);
            var unitFinalPrice = product.BasePrice + unitCustomizationPrice;
            var lineTotal = unitFinalPrice * itemRequest.Quantity;
            subtotal += lineTotal;

            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = product.Id,
                ProductNameSnapshot = product.Name,
                UnitBasePriceSnapshot = product.BasePrice,
                UnitCustomizationPrice = unitCustomizationPrice,
                UnitFinalPrice = unitFinalPrice,
                Quantity = itemRequest.Quantity,
                LineTotal = lineTotal,
                OrderItemIngredients = customizations
            };

            order.OrderItems.Add(orderItem);
        }

        var discountAmount = CalculateAutomaticDiscount(subtotal);
        var deliveryFee = request.OrderType == OrderType.Delivery ? DeliveryFeeAmount : 0m;
        var totalAmount = subtotal - discountAmount + deliveryFee;

        order.Subtotal = subtotal;
        order.DiscountAmount = discountAmount;
        order.DeliveryFee = deliveryFee;
        order.TotalAmount = totalAmount;

        await orderRepository.AddAsync(order, cancellationToken);
        await orderRepository.SaveChangesAsync(cancellationToken);

        return await LoadOrderResponseAsync(order.Id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<OrderResponse>> GetMyOrdersAsync(
        Guid userId,
        OrderStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = BuildOrderDetailQuery().Where(o => o.UserId == userId);

        if (status.HasValue)
        {
            query = query.Where(o => o.Status == status.Value);
        }

        var orders = await query
            .OrderByDescending(o => o.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return orders.Select(MapToResponse).ToList();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<OrderResponse>> GetAllAsync(
        OrderFilterRequest filter,
        CancellationToken cancellationToken = default)
    {
        var query = BuildOrderDetailQuery();

        if (filter.Status.HasValue)
        {
            query = query.Where(o => o.Status == filter.Status.Value);
        }

        if (filter.OrderType.HasValue)
        {
            query = query.Where(o => o.OrderType == filter.OrderType.Value);
        }

        if (filter.UserId.HasValue)
        {
            query = query.Where(o => o.UserId == filter.UserId.Value);
        }

        if (filter.FromUtc.HasValue)
        {
            query = query.Where(o => o.CreatedAtUtc >= filter.FromUtc.Value);
        }

        if (filter.ToUtc.HasValue)
        {
            query = query.Where(o => o.CreatedAtUtc <= filter.ToUtc.Value);
        }

        var orders = await query
            .OrderByDescending(o => o.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return orders.Select(MapToResponse).ToList();
    }

    /// <inheritdoc />
    public async Task<OrderResponse> GetByIdAsync(
        Guid orderId,
        Guid currentUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var order = await BuildOrderDetailQuery()
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken)
            ?? throw new NotFoundException("Sifariş tapılmadı.");

        if (!isAdmin && order.UserId != currentUserId)
        {
            throw new UnauthorizedAccessException("Bu sifarişə baxmaq icazəniz yoxdur.");
        }

        return MapToResponse(order);
    }

    /// <inheritdoc />
    public async Task<OrderResponse> UpdateStatusAsync(
        Guid orderId,
        OrderStatus newStatus,
        CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(orderId, cancellationToken)
            ?? throw new NotFoundException("Sifariş tapılmadı.");

        if (!IsValidAdminTransition(order.Status, newStatus))
        {
            throw new BusinessRuleException(
                $"Sifariş statusu '{order.Status}' mərhələsindən '{newStatus}' mərhələsinə keçirilə bilməz.");
        }

        order.Status = newStatus;
        orderRepository.Update(order);
        await orderRepository.SaveChangesAsync(cancellationToken);

        return await LoadOrderResponseAsync(order.Id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<OrderResponse> CancelAsync(
        Guid orderId,
        Guid currentUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(orderId, cancellationToken)
            ?? throw new NotFoundException("Sifariş tapılmadı.");

        if (!isAdmin)
        {
            if (order.UserId != currentUserId)
            {
                throw new UnauthorizedAccessException("Yalnız öz sifarişinizi ləğv edə bilərsiniz.");
            }

            if (order.Status != OrderStatus.Pending)
            {
                throw new BusinessRuleException("Müştəri yalnız 'Pending' statusunda olan sifarişi ləğv edə bilər.");
            }
        }
        else if (order.Status is OrderStatus.Completed or OrderStatus.Cancelled)
        {
            throw new BusinessRuleException("Tamamlanmış və ya artıq ləğv edilmiş sifariş ləğv edilə bilməz.");
        }

        order.Status = OrderStatus.Cancelled;
        orderRepository.Update(order);
        await orderRepository.SaveChangesAsync(cancellationToken);

        return await LoadOrderResponseAsync(order.Id, cancellationToken);
    }

    private static (List<OrderItemIngredient> Customizations, decimal UnitCustomizationPrice) BuildItemCustomizations(
        Product product,
        CreateOrderItemRequest itemRequest)
    {
        var removedIds = itemRequest.RemovedIngredientIds;
        var addedIds = itemRequest.AddedIngredientIds;

        if (removedIds.Count != removedIds.Distinct().Count())
        {
            throw new BusinessRuleException("Çıxarılacaq inqrediyent siyahısında təkrarlanan element var.");
        }

        if (addedIds.Count != addedIds.Distinct().Count())
        {
            throw new BusinessRuleException("Əlavə ediləcək inqrediyent siyahısında təkrarlanan element var.");
        }

        var overlapping = removedIds.Intersect(addedIds).Any();
        if (overlapping)
        {
            throw new BusinessRuleException("Eyni inqrediyent eyni anda həm çıxarıla, həm də əlavə edilə bilməz.");
        }

        var rulesByIngredientId = product.ProductIngredients.ToDictionary(pi => pi.IngredientId);
        var customizations = new List<OrderItemIngredient>();
        decimal unitCustomizationPrice = 0m;

        foreach (var removedId in removedIds)
        {
            if (!rulesByIngredientId.TryGetValue(removedId, out var rule) || !rule.IsDefault || !rule.IsRemovable)
            {
                throw new BusinessRuleException(
                    $"Seçilmiş inqrediyent '{product.Name}' məhsulunun standart tərkibindən çıxarıla bilməz.");
            }

            customizations.Add(new OrderItemIngredient
            {
                IngredientId = rule.IngredientId,
                IngredientNameSnapshot = rule.Ingredient.Name,
                IsAdded = false,
                ExtraPriceSnapshot = 0m
            });
        }

        foreach (var addedId in addedIds)
        {
            if (!rulesByIngredientId.TryGetValue(addedId, out var rule) || !rule.IsAddableAsExtra)
            {
                throw new BusinessRuleException(
                    $"Seçilmiş inqrediyent '{product.Name}' məhsuluna ekstra olaraq əlavə edilə bilməz.");
            }

            if (!rule.Ingredient.IsAvailable)
            {
                throw new BusinessRuleException($"'{rule.Ingredient.Name}' inqrediyenti hazırda mövcud deyil.");
            }

            var extraPrice = rule.CustomExtraPrice ?? rule.Ingredient.ExtraPrice;
            unitCustomizationPrice += extraPrice;

            customizations.Add(new OrderItemIngredient
            {
                IngredientId = rule.IngredientId,
                IngredientNameSnapshot = rule.Ingredient.Name,
                IsAdded = true,
                ExtraPriceSnapshot = extraPrice
            });
        }

        return (customizations, unitCustomizationPrice);
    }

    private static decimal CalculateAutomaticDiscount(decimal subtotal)
    {
        var rate = subtotal switch
        {
            >= HighDiscountThreshold => HighDiscountRate,
            >= StandardDiscountThreshold => StandardDiscountRate,
            _ => 0m
        };

        return Math.Round(subtotal * rate, 2, MidpointRounding.AwayFromZero);
    }

    private static bool IsValidAdminTransition(OrderStatus current, OrderStatus next)
    {
        return (current, next) switch
        {
            (OrderStatus.Pending, OrderStatus.Confirmed) => true,
            (OrderStatus.Confirmed, OrderStatus.Preparing) => true,
            (OrderStatus.Preparing, OrderStatus.Ready) => true,
            (OrderStatus.Ready, OrderStatus.Completed) => true,
            (OrderStatus.Pending or OrderStatus.Confirmed or OrderStatus.Preparing or OrderStatus.Ready, OrderStatus.Cancelled) => true,
            _ => false
        };
    }

    private static string GenerateOrderNumber()
        => $"QB-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

    private IQueryable<Order> BuildOrderDetailQuery()
        => orderRepository.Query()
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.OrderItemIngredients);

    private async Task<OrderResponse> LoadOrderResponseAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await BuildOrderDetailQuery()
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken)
            ?? throw new NotFoundException("Sifariş tapılmadı.");

        return MapToResponse(order);
    }

    private static OrderResponse MapToResponse(Order order)
    {
        var items = order.OrderItems
            .Select(oi => new OrderItemResponse(
                oi.Id,
                oi.ProductId,
                oi.ProductNameSnapshot,
                oi.UnitBasePriceSnapshot,
                oi.UnitCustomizationPrice,
                oi.UnitFinalPrice,
                oi.Quantity,
                oi.LineTotal,
                oi.OrderItemIngredients
                    .Select(oii => new OrderItemIngredientResponse(
                        oii.IngredientId,
                        oii.IngredientNameSnapshot,
                        oii.IsAdded,
                        oii.ExtraPriceSnapshot))
                    .ToList()))
            .ToList();

        return new OrderResponse(
            order.Id,
            order.OrderNumber,
            order.UserId,
            order.User.FullName,
            order.OrderType,
            order.Status,
            order.Subtotal,
            order.DiscountAmount,
            order.DeliveryFee,
            order.TotalAmount,
            order.DeliveryAddress,
            order.Notes,
            order.CreatedAtUtc,
            items);
    }
}

