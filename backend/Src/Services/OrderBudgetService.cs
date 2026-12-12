using Microsoft.EntityFrameworkCore;
using TecnoFix.Src.Data;
using TecnoFix.Src.DTO.Order;
using TecnoFix.Src.Model;
using TecnoFix.Src.Services.Interfaces;

namespace TecnoFix.Src.Services;

/// <summary>
/// Servicio para aprobar o rechazar el presupuesto de una orden (ORD-003).
/// Antes era parte de RepairOrderService; ahora es un servicio propio (cohesión).
/// </summary>
/// <param name="context">Contexto de acceso a la base de datos.</param>
public class OrderBudgetService(TecnoFixDbContext context) : IOrderBudgetService
{
    // Mensaje exigido por la tarjeta ORD-003
    private const string BUDGET_NOT_AVAILABLE_MESSAGE = "El presupuesto no está disponible para su aprobación";

    private const string ORDER_NOT_FOUND_MESSAGE = "No se encontró la orden seleccionada";

    // Comentarios que quedan en la bitácora
    private const string BUDGET_APPROVED_COMMENT = "El cliente aprobó el presupuesto.";
    private const string BUDGET_REJECTED_COMMENT = "El cliente rechazó el presupuesto. El equipo queda disponible para retiro sin reparar.";

    private readonly TecnoFixDbContext _context = context;

    /// <inheritdoc />
    public async Task<BudgetDecisionResponseDto> DecideBudgetAsync(int orderId, bool approve, int clientId)
    {
        // Se busca solo entre las órdenes del cliente: si la orden es de otro, se trata como inexistente
        var order = await _context.RepairOrders
            .FirstOrDefaultAsync(item => item.Id == orderId && item.ClientId == clientId);

        if (order is null)
        {
            return new BudgetDecisionResponseDto { IsNotFound = true, Message = ORDER_NOT_FOUND_MESSAGE };
        }

        // Solo se decide sobre una orden «Presupuestada».
        // Después de decidir la orden cambia de estado, así la decisión no se puede modificar.
        if (order.Status != OrderStatus.Budgeted)
        {
            return new BudgetDecisionResponseDto { Message = BUDGET_NOT_AVAILABLE_MESSAGE };
        }

        var newStatus = approve ? OrderStatus.InRepair : OrderStatus.Rejected;

        // La decisión y su fecha quedan en la bitácora, con el cliente como responsable
        order.Logs.Add(new OrderLog
        {
            CreatedAt = DateTime.UtcNow,
            ResponsibleId = clientId,
            PreviousStatus = order.Status,
            NewStatus = newStatus,
            Comment = approve ? BUDGET_APPROVED_COMMENT : BUDGET_REJECTED_COMMENT
        });

        order.Status = newStatus;

        await _context.SaveChangesAsync();

        return new BudgetDecisionResponseDto
        {
            Success = true,
            Message = approve ? "Presupuesto aprobado" : "Presupuesto rechazado",
            Status = newStatus.ToDisplayName(),
            StatusCode = newStatus.ToString()
        };
    }
}