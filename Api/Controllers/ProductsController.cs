namespace Api.Controllers;

/// <summary>
/// Menyu məhsullarının baxışı və Admin tərəfindən idarə olunması üçün kontroller.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService productService) : ControllerBase
{
    /// <summary>
    /// Aktiv menyu məhsullarını (istəyə bağlı kateqoriya filtri ilə) qaytarır (Public).
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ProductResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ProductResponse>>>> GetAvailable(
        [FromQuery] Guid? categoryId,
        CancellationToken cancellationToken)
    {
        var products = await productService.GetAvailableAsync(categoryId, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<ProductResponse>>.SuccessResponse(products));
    }

    /// <summary>
    /// Identifikatora görə məhsulun detallarını və fərdiləşdirmə qaydalarını qaytarır (Public).
    /// </summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductResponse>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var product = await productService.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<ProductResponse>.SuccessResponse(product));
    }

    /// <summary>
    /// Yeni məhsul və onun inqrediyent qaydalarını yaradır (Yalnız Admin).
    /// </summary>
    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<ProductResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<ProductResponse>>> Create(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var created = await productService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ApiResponse<ProductResponse>.SuccessResponse(created, "Məhsul yaradıldı."));
    }

    /// <summary>
    /// Mövcud məhsulu və inqrediyent qaydalarını yeniləyir (Yalnız Admin).
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductResponse>>> Update(
        Guid id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await productService.UpdateAsync(id, request, cancellationToken);
        return Ok(ApiResponse<ProductResponse>.SuccessResponse(updated, "Məhsul yeniləndi."));
    }

    /// <summary>
    /// Məhsulu yumşaq silmə ilə silir (Yalnız Admin).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object?>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        await productService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse<object?>.SuccessResponse(null, "Məhsul silindi."));
    }
}

