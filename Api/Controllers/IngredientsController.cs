namespace Api.Controllers;

/// <summary>
/// İnqrediyentlərin baxışı və Admin tərəfindən idarə olunması üçün kontroller.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class IngredientsController(IIngredientService ingredientService) : ControllerBase
{
    /// <summary>
    /// Mövcud inqrediyentləri qaytarır (Public).
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<IngredientResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<IngredientResponse>>>> GetAvailable(CancellationToken cancellationToken)
    {
        var ingredients = await ingredientService.GetAvailableAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<IngredientResponse>>.SuccessResponse(ingredients));
    }

    /// <summary>
    /// Identifikatora görə inqrediyent məlumatını qaytarır (Public).
    /// </summary>
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IngredientResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<IngredientResponse>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var ingredient = await ingredientService.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<IngredientResponse>.SuccessResponse(ingredient));
    }

    /// <summary>
    /// Yeni inqrediyent yaradır (Yalnız Admin).
    /// </summary>
    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<IngredientResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<IngredientResponse>>> Create(
        [FromBody] CreateIngredientRequest request,
        CancellationToken cancellationToken)
    {
        var created = await ingredientService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ApiResponse<IngredientResponse>.SuccessResponse(created, "İnqrediyent yaradıldı."));
    }

    /// <summary>
    /// Mövcud inqrediyenti yeniləyir (Yalnız Admin).
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<IngredientResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<IngredientResponse>>> Update(
        Guid id,
        [FromBody] UpdateIngredientRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await ingredientService.UpdateAsync(id, request, cancellationToken);
        return Ok(ApiResponse<IngredientResponse>.SuccessResponse(updated, "İnqrediyent yeniləndi."));
    }

    /// <summary>
    /// İnqrediyenti yumşaq silmə ilə silir (Yalnız Admin).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object?>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        await ingredientService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse<object?>.SuccessResponse(null, "İnqrediyent silindi."));
    }
}

