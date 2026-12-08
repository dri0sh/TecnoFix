using System.Net;
using Microsoft.EntityFrameworkCore;
using TecnoFix.Src.Data;
using TecnoFix.Src.DTO.Order;
using TecnoFix.Src.Model;
using TecnoFix.Src.Pdf;
using TecnoFix.Src.Services.Interfaces;

namespace TecnoFix.Src.Services;

/// <summary>
/// Implementa la actualización del estado de las órdenes (ORD-004).
/// </summary>
/// <param name="context">Contexto de acceso a la base de datos.</param>
/// <param name="repairOrderService">Servicio de órdenes; se reutiliza el seguimiento de ORD-005 para el PDF.</param>
/// <param name="emailSender">Servicio para enviar el correo al cliente.</param>
/// <param name="logger">Registra los errores al enviar el correo.</param>
public class OrderStatusService(
    TecnoFixDbContext context,
    IRepairOrderService repairOrderService,
    IEmailSender emailSender,
    ILogger<OrderStatusService> logger) : IOrderStatusService
{
    // Texto para las órdenes que aún no tienen técnico responsable
    private const string UNASSIGNED_TECHNICIAN = "Sin asignar";

    // Largo máximo del comentario (el mismo de la tabla OrderLogs)
    private const int MAX_COMMENT_LENGTH = 500;

    private readonly TecnoFixDbContext _context = context;
    private readonly IRepairOrderService _repairOrderService = repairOrderService;
    private readonly IEmailSender _emailSender = emailSender;
    private readonly ILogger<OrderStatusService> _logger = logger;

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
        var commentError = ValidateComment(cleanComment, "Debe ingresar un comentario");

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
        var emailSent = await SendReadyForPickupEmailAsync(order.Id);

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

    // Envía al cliente el aviso de retiro con el reporte de la orden adjunto
    private async Task<bool> SendReadyForPickupEmailAsync(int orderId)
    {
        try
        {
            var order = await _context.RepairOrders
                .AsNoTracking()
                .Where(order => order.Id == orderId)
                .Select(order => new
                {
                    order.OrderNumber,
                    order.BrandModel,
                    ClientName = order.Client.Name,
                    ClientEmail = order.Client.Email
                })
                .FirstAsync();

            var pdf = await GetOrderReportAsync(orderId);

            if (pdf == null)
            {
                return false;
            }

            var emailBody = $"""
                <div style="font-family: Arial, sans-serif; font-size: 14px; color: #111111; max-width: 480px;">
                    <h2 style="color: #3a35e0;">Tu equipo está listo para retiro</h2>
                    <p>Hola, {WebUtility.HtmlEncode(order.ClientName)}:</p>
                    <p>La reparación de tu equipo <strong>{WebUtility.HtmlEncode(order.BrandModel)}</strong>
                    (orden N.º {order.OrderNumber}) está terminada y ya puedes retirarlo.</p>
                    <p>Te adjuntamos el reporte de la orden con el presupuesto y el historial de la reparación.</p>
                    <hr style="border: none; border-top: 1px solid #e3e3e8; margin: 20px 0;">
                    <p style="font-size: 12px; color: #6b6b78;">Este es un correo automático, por favor no respondas.</p>
                </div>
                """;

            await _emailSender.SendEmailAsync(
                order.ClientEmail,
                $"Tu equipo está listo para retiro - Orden N.º {order.OrderNumber}",
                emailBody,
                new EmailAttachment($"orden-{order.OrderNumber}.pdf", pdf, "application/pdf"));

            return true;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "No se pudo enviar el correo de la orden {OrderId}", orderId);
            return false;
        }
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

