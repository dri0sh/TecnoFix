import { ApiFetch, ApiFetchBlob } from "./Client";
import type { OrderStatisticsDto } from "../Types/OrderStatisticsType";

/**
 * Obtiene las estadísticas de órdenes para un período determinado.
 *
 * @param startDate Fecha inicial del período (yyyy-MM-dd).
 * @param endDate Fecha final del período (yyyy-MM-dd).
 */
export function GetOrderStatistics(
    startDate: string,
    endDate: string
): Promise<OrderStatisticsDto> {
    const params = new URLSearchParams({
        startDate,
        endDate
    });

    return ApiFetch<OrderStatisticsDto>(
        `/statistics/orders?${params.toString()}`
    );
}

/**
 * Exporta las estadísticas de órdenes de un período a PDF.
 *
 * @param startDate Fecha inicial del período (yyyy-MM-dd).
 * @param endDate Fecha final del período (yyyy-MM-dd).
 */
export function ExportOrderStatisticsPdf(
    startDate: string,
    endDate: string
): Promise<Blob> {
    const params = new URLSearchParams({
        startDate,
        endDate
    });

    return ApiFetchBlob(
        `/statistics/orders/export?${params.toString()}`
    );
}
