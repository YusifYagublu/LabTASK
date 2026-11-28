namespace Api.Controllers;

/// <summary>
/// Sifarişlərin yaradılması, izlənməsi, status keçidləri və ləğv edilməsi üçün kontroller.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    /// <summary>
    /// Cari istifadəçi üçün yeni sifariş yaradır.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<OrderResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> Create(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var created = await orderService.CreateAsync(userId, request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ApiResponse<OrderResponse>.SuccessResponse(created, "Sifariş uğurla yaradıldı."));
    }

    /// <summary>
    /// Cari istifadəçinin öz sifarişlərini qaytarır.
    /// </summary>
    [HttpGet("my")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<OrderResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<OrderResponse>>>> GetMyOrders(
        [FromQuery] OrderStatus? status,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var orders = await orderService.GetMyOrdersAsync(userId, status, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<OrderResponse>>.SuccessResponse(orders));
    }

    /// <summary>
    /// Bütün sifarişləri filtrlənmiş şəkildə qaytarır (Yalnız Admin).
    /// </summary>
    [HttpGet]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<OrderResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<OrderResponse>>>> GetAll(
        [FromQuery] OrderFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var orders = await orderService.GetAllAsync(filter, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<OrderResponse>>.SuccessResponse(orders));
    }

    /// <summary>
    /// Identifikatora görə sifarişin detallarını qaytarır (Müştəri yalnız öz sifarişini görə bilər).
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var isAdmin = User.IsInRole(nameof(UserRole.Admin));
        var order = await orderService.GetByIdAsync(id, userId, isAdmin, cancellationToken);

        return Ok(ApiResponse<OrderResponse>.SuccessResponse(order));
    }

    /// <summary>
    /// Sifarişin statusunu mərhələli şəkildə yeniləyir (Yalnız Admin).
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> UpdateStatus(
        Guid id,
        [FromBody] UpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await orderService.UpdateStatusAsync(id, request.NewStatus, cancellationToken);
        return Ok(ApiResponse<OrderResponse>.SuccessResponse(updated, "Sifariş statusu yeniləndi."));
    }

    /// <summary>
    /// Sifarişi ləğv edir (Müştəri yalnız öz Pending sifarişini, Admin isə tamamlanmamış sifarişləri ləğv edə bilər).
    /// </summary>
    [HttpPatch("{id:guid}/cancel")]
    [ProducesResponseType(typeof(ApiResponse<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<OrderResponse>>> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var isAdmin = User.IsInRole(nameof(UserRole.Admin));
        var cancelled = await orderService.CancelAsync(id, userId, isAdmin, cancellationToken);

        return Ok(ApiResponse<OrderResponse>.SuccessResponse(cancelled, "Sifariş ləğv edildi."));
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("İstifadəçi identifikatoru etibarsızdır.");
        }

        return userId;
    }
}

