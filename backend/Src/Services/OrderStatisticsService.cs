using Microsoft.EntityFrameworkCore;
using TecnoFix.Src.Data;
using TecnoFix.Src.DTO.Statistics;
using TecnoFix.Src.Model;
using TecnoFix.Src.Services.Interfaces;

namespace TecnoFix.Src.Services;

/// <summary>
/// Implementa la consulta de estadísticas de órdenes de reparación (ADM-002).
/// </summary>
/// <param name="context">Contexto de acceso a la base de datos.</param>
public class OrderStatisticsService(TecnoFixDbContext context) : IOrderStatisticsService
{
    private const string UNASSIGNED_TECHNICIAN = "Sin asignar";
    private const string TIME_ZONE_ID = "America/Santiago";

    private readonly TecnoFixDbContext _context = context;

    /// <inheritdoc />
    public async Task<OrderStatisticsDto> GetOrderStatisticsAsync(
        DateOnly startDate,
        DateOnly endDate)
    {
        if (startDate > endDate)
        {
            throw new ArgumentException(
                "La fecha de inicio no puede ser posterior a la fecha de término.");
        }

        var timeZone = GetSantiagoTimeZone();

        var localStart = startDate.ToDateTime(TimeOnly.MinValue);
        var localEnd = endDate.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var startUtc = ConvertLocalDateTimeToUtc(localStart, timeZone);
        var endUtc = ConvertLocalDateTimeToUtc(localEnd, timeZone);

        var orders = _context.RepairOrders
            .AsNoTracking()
            .Where(order =>
                order.ReceivedAt >= startUtc &&
                order.ReceivedAt < endUtc);

        var ordersByStatus = await orders
            .GroupBy(order => order.Status)
            .Select(group => new
            {
                Status = group.Key,
                Quantity = group.Count()
            })
            .ToListAsync();

        var ordersByTechnician = await orders
            .GroupBy(order => new
            {
                order.ResponsibleTechnicianId,
                TechnicianName = order.ResponsibleTechnician != null
                    ? order.ResponsibleTechnician.Name
                    : UNASSIGNED_TECHNICIAN
            })
            .Select(group => new TechnicianOrderStatisticDto
            {
                TechnicianId = group.Key.ResponsibleTechnicianId,
                TechnicianName = group.Key.TechnicianName,
                Quantity = group.Count()
            })
            .OrderBy(statistic => statistic.TechnicianName)
            .ToListAsync();

        return new OrderStatisticsDto
        {
            OrdersByStatus = ordersByStatus
                .Select(statistic => new OrderStatusStatisticDto
                {
                    Status = statistic.Status.ToDisplayName(),
                    Quantity = statistic.Quantity
                })
                .OrderBy(statistic => statistic.Status)
                .ToList(),

            OrdersByTechnician = ordersByTechnician,

            // Pendiente de integración con ORD-003.
            ApprovedBudgets = null,
            RejectedBudgets = null
        };
    }

    /// <summary>
    /// Obtiene la zona horaria de Chile continental, contemplando Windows y Linux.
    /// </summary>
    private static TimeZoneInfo GetSantiagoTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(TIME_ZONE_ID);
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Pacific SA Standard Time");
        }
    }

    /// <summary>
    /// Convierte una fecha local a UTC, contemplando horas inexistentes o ambiguas
    /// durante los cambios de horario.
    /// </summary>
    private static DateTime ConvertLocalDateTimeToUtc(
        DateTime localDateTime,
        TimeZoneInfo timeZone)
    {
        while (timeZone.IsInvalidTime(localDateTime))
        {
            localDateTime = localDateTime.AddMinutes(1);
        }

        if (timeZone.IsAmbiguousTime(localDateTime))
        {
            var offsets = timeZone.GetAmbiguousTimeOffsets(localDateTime);
            var earliestOffset = offsets.Max();

            return new DateTimeOffset(localDateTime, earliestOffset).UtcDateTime;
        }

        return TimeZoneInfo.ConvertTimeToUtc(localDateTime, timeZone);
    }
}
