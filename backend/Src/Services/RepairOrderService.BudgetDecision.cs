using Microsoft.EntityFrameworkCore;
using TecnoFix.Src.DTO.Order;
using TecnoFix.Src.Model;

namespace TecnoFix.Src.Services;

/// <summary>
/// Aprobar o rechazar el presupuesto de una orden (ORD-003).
/// Es parte de RepairOrderService, en un archivo aparte para no mezclarlo con las demás tarjetas.
/// </summary>
public partial class RepairOrderService
{
    private const string BUDGET_NOT_AVAILABLE_MESSAGE = "El presupuesto no está disponible para su aprobación";
    private const string BUDGET_APPROVED_COMMENT = "El cliente aprobó el presupuesto. La orden pasa a reparación.";
    private const string BUDGET_REJECTED_COMMENT = "El cliente rechazó el presupuesto. El equipo queda disponible para retiro sin reparar.";

    /// <inheritdoc />
    public async Task<BudgetDecisionResponseDto> DecideBudgetAsync(int orderId, bool approve, int clientId)
    {
        // Solo se busca entre las órdenes del cliente autenticado
        var order = await _context.RepairOrders
            .FirstOrDefaultAsync(o => o.Id == orderId && o.ClientId == clientId);

        if (order is null)
        {
            return new BudgetDecisionResponseDto
            {
                Success = false,
                IsNotFound = true,
                Message = "La orden seleccionada no existe."
            };
        }

        // La orden debe estar «Presupuestada». Tras decidir deja de estarlo,
        // por eso la decisión no se puede modificar.
        if (order.Status != OrderStatus.Budgeted)
        {
            return new BudgetDecisionResponseDto
            {
                Success = false,
                Message = BUDGET_NOT_AVAILABLE_MESSAGE
            };
        }

        var previousStatus = order.Status;
        var newStatus = approve ? OrderStatus.InRepair : OrderStatus.Rejected;

        order.Status = newStatus;

        // La decisión y su fecha quedan en la bitácora, con el cliente como responsable
        order.Logs.Add(new OrderLog
        {
            CreatedAt = DateTime.UtcNow,
            ResponsibleId = clientId,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            Comment = approve ? BUDGET_APPROVED_COMMENT : BUDGET_REJECTED_COMMENT
        });

        await _context.SaveChangesAsync();

        return new BudgetDecisionResponseDto
        {
            Success = true,
            Message = approve
                ? "Presupuesto aprobado. Tu orden pasó a «En reparación»."
                : "Presupuesto rechazado. Tu equipo queda disponible para retiro sin reparar.",
            Status = newStatus.ToDisplayName(),
            StatusCode = newStatus.ToString()
        };
    }
}