using TecnoFix.Src.DTO.Statistics;

namespace TecnoFix.Src.Services.Interfaces;

/// <summary>
/// Operaciones para generar informes PDF de estadísticas de órdenes.
/// </summary>
public interface IOrderStatisticsPdfService
{
    /// <summary>
    /// Genera un informe PDF con las estadísticas de órdenes.
    /// </summary>
    byte[] GenerateOrderStatisticsPdf(
        OrderStatisticsDto statistics,
        DateOnly startDate,
        DateOnly endDate);
}
