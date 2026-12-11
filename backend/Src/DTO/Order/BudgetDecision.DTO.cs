namespace TecnoFix.Src.DTO.Order;

/// <summary>
/// Decisión del cliente sobre el presupuesto de una orden (ORD-003).
/// </summary>
public class BudgetDecisionRequestDto
{
    /// <summary>
    /// True para aprobar y false para rechazar.
    /// Es nulo si el cliente no envió la decisión.
    /// </summary>
    public bool? Approve { get; set; }
}

/// <summary>
/// Resultado de la decisión sobre el presupuesto (ORD-003).
/// </summary>
public class BudgetDecisionResponseDto
{
    public bool Success { get; set; }

    /// <summary>
    /// Indica que la orden no existe o no pertenece al cliente.
    /// </summary>
    public bool IsNotFound { get; set; }

    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Nuevo estado en español, por ejemplo «En reparación».
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Código del nuevo estado, por ejemplo InRepair.
    /// </summary>
    public string StatusCode { get; set; } = string.Empty;
}