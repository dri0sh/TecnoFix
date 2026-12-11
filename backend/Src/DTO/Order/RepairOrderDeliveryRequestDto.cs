namespace TecnoFix.Src.DTO.Order;

/// <summary>
/// Datos necesarios para registrar la entrega de un equipo (ORD-006).
/// </summary>
public class RepairOrderDeliveryRequestDto
{
    /// <summary>
    /// Nombre de la persona que retira el equipo (obligatorio).
    /// </summary>
    public string? DeliveredTo { get; set; }

    /// <summary>
    /// Observaciones de la entrega (opcional).
    /// </summary>
    public string? DeliveryObservations { get; set; }
}