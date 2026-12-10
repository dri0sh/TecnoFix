using TecnoFix.Src.DTO.Order;

namespace TecnoFix.Src.Services.Interfaces;

/// <summary>
/// Operaciones relacionadas con la entrega de órdenes.
/// </summary>
public interface IRepairOrderDeliveryService
{
    Task<List<RepairOrderDeliveryListDto>> GetOrdersForDeliveryAsync();

    Task<RepairOrderDeliveryResponseDto> RegisterDeliveryAsync(
        int orderId,
        RepairOrderDeliveryRequestDto request,
        int responsibleId);
}