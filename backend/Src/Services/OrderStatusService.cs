using Microsoft.EntityFrameworkCore;
using TecnoFix.Src.Data;
using TecnoFix.Src.DTO.Order;
using TecnoFix.Src.Model;
using TecnoFix.Src.Services.Interfaces;

namespace TecnoFix.Src.Services;

/// <summary>
/// Implementa la actualización del estado de las órdenes (ORD-004).
/// Solo se encarga de los estados y la bitácora; el reporte y el correo están en sus propios servicios.
/// </summary>
/// <param name="context">Contexto de acceso a la base de datos.</param>
/// <param name="reportService">Servicio que genera el reporte PDF de la orden.</param>
/// <param name="notificationService">Servicio que avisa al cliente por correo.</param>
public class OrderStatusService(
    TecnoFixDbContext context,
    IOrderReportService reportService,
    IOrderNotificationService notificationService) : IOrderStatusService
{
    // Texto para las órdenes que aún no tienen técnico responsable
    private const string UNASSIGNED_TECHNICIAN = "Sin asignar";

    // Largo máximo del comentario (el mismo de la tabla OrderLogs)
    private const int MAX_COMMENT_LENGTH = 500;

    private readonly TecnoFixDbContext _context = context;
    private readonly IOrderReportService _reportService = reportService;
    private readonly IOrderNotificationService _notificationService = notificationService;

    /// <inheritdoc />
    public async Task<List<OrderStatusListItemDto>> GetOrdersAsync()
    {
        return await _context.RepairOrders
            .OrderBy(order => order.ReceivedAt)
            .Select(order => new OrderStatusListItemDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber.ToString(),
                ClientName = order.Client.Name,
                EquipmentType = order.EquipmentType.Name,
                BrandModel = order.BrandModel,
                ReportedFault = order.ReportedFault,
                Status = order.Status.ToDisplayName(),
                ResponsibleTechnician = order.ResponsibleTechnician == null
                    ? UNASSIGNED_TECHNICIAN
                    : order.ResponsibleTechnician.Name,
                CanUpdate = order.Status == OrderStatus.InRepair
            })
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<OrderStatusResultDto> RegisterProgressAsync(int orderId, string? comment, int technicianId)
    {
        // 1. El comentario es obligatorio
        var cleanComment = comment?.Trim() ?? string.Empty;
        var commentError = ValidateComment(cleanComment, "Debe ingresar un comentario del avance");

        if (commentError != null)
        {
            return new OrderStatusResultDto
            {
                Success = false,
                FieldErrors = { ["comment"] = commentError }
            };
        }

        // 2. La orden debe existir y estar En reparación
        var order = await _context.RepairOrders.FirstOrDefaultAsync(order => order.Id == orderId);

        if (order == null || order.Status != OrderStatus.InRepair)
        {
            return new OrderStatusResultDto
            {
                Success = false,
                Message = "Solo se pueden registrar avances en órdenes En reparación"
            };
        }

        // 3. El avance queda en la bitácora sin cambiar el estado
        order.Logs.Add(new OrderLog
        {
            CreatedAt = DateTime.UtcNow,
            ResponsibleId = technicianId,
            PreviousStatus = OrderStatus.InRepair,
            NewStatus = OrderStatus.InRepair,
            Comment = cleanComment
        });

        await _context.SaveChangesAsync();

        return new OrderStatusResultDto
        {
            Success = true,
            Message = "El avance se registró correctamente"
        };
    }

    /// <inheritdoc />
    public async Task<OrderStatusResultDto> MarkReadyForPickupAsync(int orderId, string? comment, int technicianId)
    {
        // 1. El comentario es obligatorio
        var cleanComment = comment?.Trim() ?? string.Empty;
        var commentError = ValidateComment(cleanComment, "Debe ingresar un comentario del avance");

        if (commentError != null)
        {
            return new OrderStatusResultDto
            {
                Success = false,
                FieldErrors = { ["comment"] = commentError }
            };
        }

        // 2. Solo una orden En reparación puede pasar a Lista para retiro
        var order = await _context.RepairOrders.FirstOrDefaultAsync(order => order.Id == orderId);

        if (order == null || order.Status != OrderStatus.InRepair)
        {
            return new OrderStatusResultDto
            {
                Success = false,
                Message = "Solo las órdenes En reparación pueden pasar a Lista para retiro"
            };
        }

        // 3. Cambia el estado y deja el evento en la bitácora.
        // El técnico responsable de la orden no cambia.
        order.Status = OrderStatus.ReadyForPickup;

        order.Logs.Add(new OrderLog
        {
            CreatedAt = DateTime.UtcNow,
            ResponsibleId = technicianId,
            PreviousStatus = OrderStatus.InRepair,
            NewStatus = OrderStatus.ReadyForPickup,
            Comment = cleanComment
        });

        await _context.SaveChangesAsync();

        // 4. Se avisa al cliente por correo con el reporte en PDF.
        // Si el correo falla, el cambio de estado se mantiene igual.
        var emailSent = await _notificationService.SendReadyForPickupAsync(order.Id);

        return new OrderStatusResultDto
        {
            Success = true,
            EmailSent = emailSent,
            Message = emailSent
                ? "La orden quedó Lista para retiro y se envió el correo al cliente"
                : "El estado se actualizó, pero no se pudo enviar el correo al cliente"
        };
    }

    /// <inheritdoc />
    public async Task<byte[]?> GetOrderReportAsync(int orderId)
    {
        // El reporte lo arma OrderReportService; se usa en el endpoint y en el correo
        return await _reportService.GetOrderReportAsync(orderId);
    }

    // Revisa el comentario; se usa en el avance y en el cambio a Lista para retiro
    private static string? ValidateComment(string comment, string emptyMessage)
    {
        if (comment.Length == 0)
        {
            return emptyMessage;
        }

        if (comment.Length > MAX_COMMENT_LENGTH)
        {
            return $"El comentario no puede superar los {MAX_COMMENT_LENGTH} caracteres";
        }

        return null;
    }
}

