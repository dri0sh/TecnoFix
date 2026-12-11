using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecnoFix.Src.DTO.Statistics;
using TecnoFix.Src.Services.Interfaces;

namespace TecnoFix.Src.Controller;

/// <summary>
/// Controlador para la consulta y exportación de estadísticas de órdenes (ADM-002).
/// </summary>
[ApiController]
[Route("api/statistics/orders")]
[Authorize(Roles = "Administrador")]
public class OrderStatisticsController(
    IOrderStatisticsService orderStatisticsService,
    IOrderStatisticsPdfService orderStatisticsPdfService) : ControllerBase
{
    private readonly IOrderStatisticsService _orderStatisticsService = orderStatisticsService;
    private readonly IOrderStatisticsPdfService _orderStatisticsPdfService = orderStatisticsPdfService;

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

    /// <summary>
    /// Exporta las estadísticas de órdenes del período indicado a PDF.
    /// </summary>
    [HttpGet("export")]
    public async Task<IActionResult> ExportOrderStatistics(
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

        var pdf = _orderStatisticsPdfService.GenerateOrderStatisticsPdf(
            statistics,
            startDate.Value,
            endDate.Value);

        var fileName = $"estadisticas-ordenes-{startDate:yyyyMMdd}-{endDate:yyyyMMdd}.pdf";

        return File(pdf, "application/pdf", fileName);
    }
}
