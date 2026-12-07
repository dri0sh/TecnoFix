namespace TecnoFix.Src.DTO.Statistics
{
    public class OrderStatisticsDto
    {
        public List<OrderStatusStatisticDto> OrdersByStatus { get; set; } = [];
        public List<TechnicianOrderStatisticDto> OrdersByTechnician { get; set; } = [];
        public int? ApprovedBudgets { get; set; }
        public int? RejectedBudgets { get; set; }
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
