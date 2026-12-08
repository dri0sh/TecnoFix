using System.Collections.Generic;
namespace TecnoFix.Src.DTO.Order;

/// <summary>
/// Resultado del registro de entrega.
/// </summary>
public class RepairOrderDeliveryResponseDto
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public Dictionary<string, string> FieldErrors { get; set; } = [];
}