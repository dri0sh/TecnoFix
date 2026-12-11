namespace TecnoFix.Src.DTO.Order;

/// <summary>
/// Información de una orden disponible para entrega (ORD-006).
/// </summary>
public class RepairOrderDeliveryListDto
{
    public int Id { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public string ClientName { get; set; } = string.Empty;

    public string EquipmentType { get; set; } = string.Empty;

    public string BrandModel { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;
}
