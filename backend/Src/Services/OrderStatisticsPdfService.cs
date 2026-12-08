using TecnoFix.Src.DTO.Statistics;
using TecnoFix.Src.Pdf;
using TecnoFix.Src.Services.Interfaces;

namespace TecnoFix.Src.Services;

/// <summary>
/// Genera informes PDF con estadísticas de órdenes de reparación (ADM-002).
/// </summary>
public class OrderStatisticsPdfService : IOrderStatisticsPdfService
{
    /// <inheritdoc />
    public byte[] GenerateOrderStatisticsPdf(
        OrderStatisticsDto statistics,
        DateOnly startDate,
        DateOnly endDate)
    {
        ArgumentNullException.ThrowIfNull(statistics);

        if (startDate > endDate)
        {
            throw new ArgumentException(
                "La fecha de inicio no puede ser posterior a la fecha de término.");
        }

        return new OrderStatisticsDocument(
            statistics,
            startDate,
            endDate).ToPdf();
    }
}

