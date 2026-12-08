namespace TecnoFix.Src.DTO.Order;

/// <summary>
/// Orden que se muestra en el listado de actualizar estado (ORD-004).
/// </summary>
public class OrderStatusListItemDto
{
    public int Id { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public string ClientName { get; set; } = string.Empty;

    public string EquipmentType { get; set; } = string.Empty;

    public string BrandModel { get; set; } = string.Empty;

    public string ReportedFault { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string ResponsibleTechnician { get; set; } = string.Empty;

    // Solo las órdenes En reparación se pueden actualizar
    public bool CanUpdate { get; set; }
}

/// <summary>
/// Datos que envía el técnico al registrar un avance o cambiar el estado.
/// </summary>
public class OrderStatusRequestDto
{
    public string? Comment { get; set; }
}

/// <summary>
/// Resultado de registrar un avance o cambiar el estado.
/// </summary>
public class OrderStatusResultDto
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    // Indica si se pudo enviar el correo al cliente (solo al pasar a Lista para retiro)
    public bool EmailSent { get; set; }

    // Errores por campo, para mostrarlos debajo de cada uno
    public Dictionary<string, string> FieldErrors { get; set; } = [];
}