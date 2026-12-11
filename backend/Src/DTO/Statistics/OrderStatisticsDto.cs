namespace TecnoFix.Src.DTO.Statistics
{
    public class OrderStatisticsDto
    {
        public List<OrderStatusStatisticDto> OrdersByStatus { get; set; } = [];
        public List<TechnicianOrderStatisticDto> OrdersByTechnician { get; set; } = [];

        public int ApprovedBudgets { get; set; }
        public int RejectedBudgets { get; set; }

        /// <summary>
        /// Tiempo promedio de atención en días corridos.
        /// Es nulo cuando no existen órdenes entregadas en el período.
        /// </summary>
        public decimal? AverageAttentionTimeDays { get; set; }

        /// <summary>
        /// Monto total facturado por órdenes entregadas.
        /// </summary>
        public decimal TotalInvoiced { get; set; }
    }

    public class OrderStatusStatisticDto
    {
        public string Status { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }

    public class TechnicianOrderStatisticDto
    {
        public int? TechnicianId { get; set; }
        public string TechnicianName { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}

