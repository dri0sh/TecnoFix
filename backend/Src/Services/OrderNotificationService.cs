using System.Net;
using Microsoft.EntityFrameworkCore;
using TecnoFix.Src.Data;
using TecnoFix.Src.Services.Interfaces;

namespace TecnoFix.Src.Services;

/// <summary>
/// Avisa al cliente por correo cuando su orden cambia de estado (ORD-004).
/// Arma el mensaje, adjunta el reporte PDF y lo envía.
/// </summary>
/// <param name="context">Contexto de acceso a la base de datos.</param>
/// <param name="reportService">Servicio que genera el reporte PDF que se adjunta.</param>
/// <param name="emailSender">Servicio para enviar el correo al cliente.</param>
/// <param name="logger">Registra los errores al enviar el correo.</param>
public class OrderNotificationService(
    TecnoFixDbContext context,
    IOrderReportService reportService,
    IEmailSender emailSender,
    ILogger<OrderNotificationService> logger) : IOrderNotificationService
{
    private readonly TecnoFixDbContext _context = context;
    private readonly IOrderReportService _reportService = reportService;
    private readonly IEmailSender _emailSender = emailSender;
    private readonly ILogger<OrderNotificationService> _logger = logger;

    /// <inheritdoc />
    public async Task<bool> SendReadyForPickupAsync(int orderId)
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

            var pdf = await _reportService.GetOrderReportAsync(orderId);

            if (pdf == null)
            {
                return false;
            }

            var emailBody = $"""
                <div style="font-family: Arial, sans-serif; font-size: 14px; color: #111111; max-width: 480px;">
                    <h2 style="color: #3a35e0;">Tu equipo está listo para retiro</h2>
                    <p>Hola, {WebUtility.HtmlEncode(order.ClientName)}:</p>
                    <p>Tu equipo <strong>{WebUtility.HtmlEncode(order.BrandModel)}</strong>
                    (orden N.º {order.OrderNumber}) ya está disponible para retiro.</p>
                    <p>Te adjuntamos el reporte de la orden con el presupuesto y el historial de la atención.</p>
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
}
