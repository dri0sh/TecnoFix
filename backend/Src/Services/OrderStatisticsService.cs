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

        // Todos los indicadores utilizan la fecha de recepción de la orden.
        var orders = _context.RepairOrders
            .AsNoTracking()
            .Where(order =>
                order.ReceivedAt >= startUtc &&
                order.ReceivedAt < endUtc);

        // 1. Cantidad de órdenes agrupadas por su estado actual.
        var ordersByStatus = await orders
            .GroupBy(order => order.Status)
            .Select(group => new
            {
                Status = group.Key,
                Quantity = group.Count()
            })
            .ToListAsync();

        // 2. Cantidad de órdenes agrupadas por técnico responsable.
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

        // 3. Decisiones de presupuestos registradas en la bitácora.
        // Se utiliza la transición desde Presupuestada para identificar
        // la decisión del cliente, independientemente del estado actual.
        var budgetDecisions = _context.OrderLogs
            .AsNoTracking()
            .Where(log =>
                log.RepairOrder.ReceivedAt >= startUtc &&
                log.RepairOrder.ReceivedAt < endUtc &&
                log.PreviousStatus == OrderStatus.Budgeted);

        var approvedBudgets = await budgetDecisions
            .CountAsync(log => log.NewStatus == OrderStatus.InRepair);

        var rejectedBudgets = await budgetDecisions
            .CountAsync(log => log.NewStatus == OrderStatus.Rejected);

        // 4. Órdenes entregadas en el período de recepción consultado.
        // Se incluyen las rechazadas que posteriormente fueron entregadas.
        var deliveredOrders = await orders
            .Where(order =>
                order.Status == OrderStatus.Delivered &&
                order.DeliveredAt != null)
            .Select(order => new
            {
                order.ReceivedAt,
                order.DeliveredAt
            })
            .ToListAsync();

        decimal? averageAttentionTimeDays = null;

        if (deliveredOrders.Count > 0)
        {
            var averageDays = deliveredOrders.Average(order =>
                (decimal)(order.DeliveredAt!.Value - order.ReceivedAt).Ticks /
                TimeSpan.TicksPerDay);

            averageAttentionTimeDays = Math.Round(
                averageDays,
                1,
                MidpointRounding.AwayFromZero);
        }

        // 5. Monto facturado por órdenes entregadas con presupuesto aprobado.
        // Las órdenes rechazadas entregadas no generan cobro.
        var totalInvoiced = await orders
            .Where(order =>
                order.Status == OrderStatus.Delivered &&
                order.DeliveredAt != null &&
                order.Logs.Any(log =>
                    log.PreviousStatus == OrderStatus.Budgeted &&
                    log.NewStatus == OrderStatus.InRepair))
            .SumAsync(order => order.TotalCost ?? 0m);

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

            ApprovedBudgets = approvedBudgets,
            RejectedBudgets = rejectedBudgets,

            AverageAttentionTimeDays = averageAttentionTimeDays,
            TotalInvoiced = totalInvoiced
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
