namespace TecnoFix.Src.Services.Interfaces;

/// <summary>
/// Avisos al cliente por correo sobre su orden (ORD-004).
/// </summary>
public interface IOrderNotificationService
{
    /// <summary>
    /// Avisa al cliente que su equipo está disponible para retiro, con el reporte PDF adjunto.
    /// </summary>
    /// <param name="orderId">Id de la orden.</param>
    /// <returns>true si el correo se envió; false si no se pudo enviar.</returns>
    Task<bool> SendReadyForPickupAsync(int orderId);
}
