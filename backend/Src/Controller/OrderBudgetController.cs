using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecnoFix.Src.DTO.Order;
using TecnoFix.Src.Services.Interfaces;

namespace TecnoFix.Src.Controller;

/// <summary>
/// Controlador para aprobar o rechazar el presupuesto de una orden (ORD-003).
/// Comparte el prefijo api/orders con los demás controladores de órdenes.
/// </summary>
/// <param name="orderBudgetService">Servicio de presupuestos inyectado.</param>
[ApiController]
[Route("api/orders")]
public class OrderBudgetController(IOrderBudgetService orderBudgetService) : ControllerBase
{
    // Depende solo del servicio de presupuestos, no de todo el servicio de órdenes (bajo acoplamiento)
    private readonly IOrderBudgetService _orderBudgetService = orderBudgetService;

    /// <summary>
    /// Registra la decisión del cliente sobre el presupuesto de su orden.
    /// </summary>
    /// <returns>200 si se registró, 400 si no se puede decidir, 404 si la orden no es del cliente.</returns>
    [Authorize(Roles = "Cliente")]
    [HttpPut("{orderId:int}/budget-decision")]
    public async Task<IActionResult> DecideBudget(int orderId, [FromBody] BudgetDecisionRequestDto request)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
        {
            return Unauthorized(new { message = "No se pudo identificar al usuario autenticado" });
        }

        if (request.Approve is null)
        {
            return BadRequest(new { message = "Debe indicar si aprueba o rechaza el presupuesto" });
        }

        var result = await _orderBudgetService.DecideBudgetAsync(orderId, request.Approve.Value, userId.Value);

        if (result.IsNotFound)
        {
            return NotFound(new { message = result.Message });
        }

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new { message = result.Message, status = result.Status, statusCode = result.StatusCode });
    }

    /// <summary>
    /// Obtiene el id del usuario autenticado desde el token.
    /// </summary>
    private int? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        return int.TryParse(value, out var id) ? id : null;
    }
}