using Microsoft.EntityFrameworkCore;
using TecnoFix.Src.Data;
using TecnoFix.Src.DTO.Order;
using TecnoFix.Src.Model;
using TecnoFix.Src.Services.Interfaces;
using TecnoFix.Src.Utils;

namespace TecnoFix.Src.Services;

/// <summary>
/// Implementa las operaciones relacionadas con la entrega de órdenes.
/// </summary>
public class RepairOrderDeliveryService(TecnoFixDbContext context)
    : IRepairOrderDeliveryService
{
    private readonly TecnoFixDbContext _context = context;

    /// <summary>
    /// Obtiene las órdenes disponibles para registrar su entrega.
    /// </summary>
    public async Task<List<RepairOrderDeliveryListDto>> GetOrdersForDeliveryAsync()
    {
        return await _context.RepairOrders
            .Where(order =>
                order.Status == OrderStatus.ReadyForPickup ||
                order.Status == OrderStatus.Rejected)
            .OrderBy(order => order.ReceivedAt)
            .Select(order => new RepairOrderDeliveryListDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber.ToString(),
                ClientName = order.Client.Name,
                EquipmentType = order.EquipmentType.Name,
                BrandModel = order.BrandModel,
                Status = order.Status.ToDisplayName()
            })
            .ToListAsync();
    }

    /// <summary>
    /// Registra la entrega de una orden de reparación.
    /// </summary>
    public async Task<RepairOrderDeliveryResponseDto> RegisterDeliveryAsync(
        int orderId,
        RepairOrderDeliveryRequestDto request,
        int responsibleId)
    {
        var result = new RepairOrderDeliveryResponseDto();

        var deliveredTo = (request.DeliveredTo ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(deliveredTo))
        {
            result.FieldErrors["deliveredTo"] =
                "Debe ingresar el nombre de la persona que retira el equipo";
        }
        else if (deliveredTo.Length > 150)
        {
            result.FieldErrors["deliveredTo"] =
                "El nombre no puede superar los 150 caracteres";
        }

        var observations = string.IsNullOrWhiteSpace(request.DeliveryObservations)
            ? null
            : request.DeliveryObservations.Trim();

        if (observations != null && observations.Length > 500)
        {
            result.FieldErrors["deliveryObservations"] =
                "Las observaciones no pueden superar los 500 caracteres";
        }

        if (result.FieldErrors.Count > 0)
        {
            result.Success = false;
            result.Message = result.FieldErrors.Values.First();
            return result;
        }

        var order = await _context.RepairOrders
            .FirstOrDefaultAsync(order => order.Id == orderId);

        if (order == null)
        {
            result.Success = false;
            result.Message = "La orden seleccionada no existe.";
            return result;
        }

        if (order.Status != OrderStatus.ReadyForPickup &&
            order.Status != OrderStatus.Rejected)
        {
            result.Success = false;
            result.Message = "El equipo aún no está listo para retiro.";
            return result;
        }

        var previousStatus = order.Status;
        var now = DateTime.UtcNow;

        order.DeliveredTo = deliveredTo;
        order.DeliveryObservations = observations;
        order.DeliveredAt = now;
        order.Status = OrderStatus.Delivered;

        order.Logs.Add(new OrderLog
        {
            CreatedAt = now,
            ResponsibleId = responsibleId,
            PreviousStatus = previousStatus,
            NewStatus = OrderStatus.Delivered,
            Comment = "Equipo entregado a " + deliveredTo +
                      (observations != null ? ". Observaciones: " + observations : ".")
        });

        await _context.SaveChangesAsync();

        result.Success = true;
        result.Message = "La entrega del equipo se registró correctamente.";

        return result;
    }
}