using TecnoFix.Src.DTO.Order;

namespace TecnoFix.Src.Services.Interfaces;

/// <summary>
/// Actualización del estado de las órdenes (ORD-004).
/// </summary>
public interface IOrderStatusService
{
    Task<List<OrderStatusListItemDto>> GetOrdersAsync();
    Task<OrderStatusResultDto> RegisterProgressAsync(int orderId, string? comment, int technicianId);
    Task<OrderStatusResultDto> MarkReadyForPickupAsync(int orderId, string? comment, int technicianId);
    Task<byte[]?> GetOrderReportAsync(int orderId);
}