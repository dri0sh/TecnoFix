using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecnoFix.Src.DTO.Statistics;
using TecnoFix.Src.Services.Interfaces;

namespace TecnoFix.Src.Controller;

/// <summary>
/// Controlador para la consulta de estadísticas de órdenes (ADM-002).
/// </summary>
/// <param name="orderStatisticsService">Servicio de estadísticas inyectado.</param>
[ApiController]
[Route("api/statistics/orders")]
[Authorize(Roles = "Administrador")]
public class OrderStatisticsController(
    IOrderStatisticsService orderStatisticsService) : ControllerBase
{
    private readonly IOrderStatisticsService _orderStatisticsService = orderStatisticsService;

    /// <summary>
    /// Obtiene las estadísticas de órdenes recibidas dentro del período indicado.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<OrderStatisticsDto>> GetOrderStatistics(
        [FromQuery] DateOnly? startDate,
        [FromQuery] DateOnly? endDate)
    {
        if (startDate is null || endDate is null)
        {
            return BadRequest(new
            {
                message = "Debe indicar las fechas de inicio y término."
            });
        }

        if (startDate > endDate)
        {
            return BadRequest(new
            {
                message = "La fecha de inicio no puede ser posterior a la fecha de término."
            });
        }

        var statistics = await _orderStatisticsService.GetOrderStatisticsAsync(
            startDate.Value,
            endDate.Value);

        return Ok(statistics);
    }
}
