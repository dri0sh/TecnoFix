namespace TecnoFix.Src.Services.Interfaces;

/// <summary>
/// Generación del reporte PDF de una orden (ORD-004).
/// </summary>
public interface IOrderReportService
{
    /// <summary>
    /// Genera el reporte PDF de la orden con su presupuesto y bitácora.
    /// </summary>
    /// <param name="orderId">Id de la orden.</param>
    /// <returns>El PDF en bytes, o null si la orden no existe.</returns>
    Task<byte[]?> GetOrderReportAsync(int orderId);
}
