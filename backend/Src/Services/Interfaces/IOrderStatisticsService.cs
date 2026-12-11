using TecnoFix.Src.DTO.Statistics;

namespace TecnoFix.Src.Services.Interfaces;

/// <summary>
/// Operaciones para consultar estadísticas de órdenes de reparación.
/// </summary>
public interface IOrderStatisticsService
{
    /// <summary>
    /// Obtiene las estadísticas de órdenes recibidas dentro del período indicado.
    /// </summary>
    Task<OrderStatisticsDto> GetOrderStatisticsAsync(
        DateOnly startDate,
        DateOnly endDate);
}
