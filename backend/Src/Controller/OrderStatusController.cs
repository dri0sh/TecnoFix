using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecnoFix.Src.DTO.Order;
using TecnoFix.Src.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace TecnoFix.Src.Controller;

/// <summary>
/// Controlador para actualizar el estado de las órdenes (ORD-004).
/// </summary>
/// <param name="orderStatusService">Servicio de ORD-004 inyectado.</param>
[ApiController]
[Route("api/orders/status")]
[Authorize(Roles = "Tecnico")]
public class OrderStatusController(IOrderStatusService orderStatusService) : ControllerBase
{
    private readonly IOrderStatusService _orderStatusService = orderStatusService;

    /// <summary>
    /// Entrega todas las órdenes con su técnico responsable.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<OrderStatusListItemDto>>> GetOrders()
    {
        var orders = await _orderStatusService.GetOrdersAsync();
        return Ok(orders);
    }

    /// <summary>
    /// Registra un avance en una orden En reparación, sin cambiar su estado.
    /// </summary>
    [HttpPost("{orderId:int}/progress")]
    public async Task<ActionResult<OrderStatusResultDto>> RegisterProgress(
        int orderId,
        [FromBody] OrderStatusRequestDto request)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
        {
            return Unauthorized(new { message = "No se pudo identificar al usuario autenticado" });
        }

        var result = await _orderStatusService.RegisterProgressAsync(orderId, request.Comment, userId.Value);

        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Cambia una orden de En reparación a Lista para retiro.
    /// </summary>
    [HttpPut("{orderId:int}/ready-for-pickup")]
    public async Task<ActionResult<OrderStatusResultDto>> MarkReadyForPickup(
        int orderId,
        [FromBody] OrderStatusRequestDto request)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
        {
            return Unauthorized(new { message = "No se pudo identificar al usuario autenticado" });
        }

        var result = await _orderStatusService.MarkReadyForPickupAsync(orderId, request.Comment, userId.Value);

        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Descarga el reporte PDF de una orden.
    /// </summary>
    [HttpGet("{orderId:int}/report")]
    public async Task<IActionResult> GetOrderReport(int orderId)
    {
        var pdf = await _orderStatusService.GetOrderReportAsync(orderId);

        if (pdf == null)
        {
            return NotFound(new { message = "La orden no existe" });
        }

        return File(pdf, "application/pdf", "reporte-orden.pdf");
    }

    // Lee el id del usuario desde el token
    private int? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        return int.TryParse(value, out var id) ? id : null;
    }
}