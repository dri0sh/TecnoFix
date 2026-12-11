/**
 * Estadísticas de órdenes de reparación para un período.
 */
export interface OrderStatisticsDto {
    ordersByStatus: OrderStatusStatisticDto[];
    ordersByTechnician: TechnicianOrderStatisticDto[];
    approvedBudgets: number;
    rejectedBudgets: number;
    averageAttentionTimeDays: number | null;
    totalInvoiced: number;
}

/**
 * Cantidad de órdenes agrupadas por estado.
 */
export interface OrderStatusStatisticDto {
    status: string;
    quantity: number;
}

/**
 * Cantidad de órdenes agrupadas por técnico responsable.
 */
export interface TechnicianOrderStatisticDto {
    technicianId: number | null;
    technicianName: string;
    quantity: number;
}
