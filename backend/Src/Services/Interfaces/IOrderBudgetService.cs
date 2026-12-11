using TecnoFix.Src.DTO.Order;

namespace TecnoFix.Src.Services.Interfaces;

/// <summary>
/// Operaciones sobre la decisión del cliente frente al presupuesto (ORD-003).
/// Se separó de IRepairOrderService para que cada servicio tenga una sola responsabilidad.
/// </summary>
public interface IOrderBudgetService
{
    /// <summary>
    /// Aprueba o rechaza el presupuesto de una orden del cliente indicado.
    /// </summary>
    Task<BudgetDecisionResponseDto> DecideBudgetAsync(int orderId, bool approve, int clientId);
}