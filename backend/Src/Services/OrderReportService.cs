using Microsoft.EntityFrameworkCore;
using TecnoFix.Src.Data;
using TecnoFix.Src.Pdf;
using TecnoFix.Src.Services.Interfaces;

namespace TecnoFix.Src.Services;

/// <summary>
/// Genera el reporte PDF de una orden (ORD-004), con el formato del seguimiento de ORD-005.
/// </summary>
/// <param name="context">Contexto de acceso a la base de datos.</param>
/// <param name="repairOrderService">Servicio de órdenes; se reutiliza el seguimiento de ORD-005 para el PDF.</param>
public class OrderReportService(
    TecnoFixDbContext context,
    IRepairOrderService repairOrderService) : IOrderReportService
{
    private readonly TecnoFixDbContext _context = context;
    private readonly IRepairOrderService _repairOrderService = repairOrderService;

    /// <inheritdoc />
    public async Task<byte[]?> GetOrderReportAsync(int orderId)
    {
        var order = await _context.RepairOrders
            .AsNoTracking()
            .Where(order => order.Id == orderId)
            .Select(order => new { order.Id, order.ClientId, ClientName = order.Client.Name })
            .FirstOrDefaultAsync();

        if (order == null)
        {
            return null;
        }

        // Se reutilizan los datos del seguimiento de ORD-005
        var tracking = await _repairOrderService.GetOrderTrackingAsync(order.Id, order.ClientId);

        if (tracking == null)
        {
            return null;
        }

        return new OrderReportDocument(tracking, order.ClientName).ToPdf();
    }
}
