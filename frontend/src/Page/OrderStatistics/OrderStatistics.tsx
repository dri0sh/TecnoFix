import { useMemo, useState, type FormEvent } from "react";
import DatePicker, { registerLocale } from "react-datepicker";
import { es } from "date-fns/locale/es";

import { ApiError } from "../../Api/Client";
import {
    ExportOrderStatisticsPdf,
    GetOrderStatistics
} from "../../Api/OrderStatistics";
import type { OrderStatisticsDto } from "../../Types/OrderStatisticsType";
import { HelpTooltip } from "../../Components/HelpTooltip";
import { ShowError, ShowSuccessToast } from "../../Utils/Alert";

import "../../StandardPage.css";
import "./OrderStatistics.css";
import "react-datepicker/dist/react-datepicker.css";

registerLocale("es", es);

interface DateFieldErrors {
    startDate?: string;
    endDate?: string;
}

const CONNECTION_ERROR_MESSAGE =
    "No se pudo conectar con el servidor. Intenta nuevamente.";

/**
 * Convierte una fecha del calendario al formato yyyy-MM-dd.
 */
function FormatDateToInputValue(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");

    return `${year}-${month}-${day}`;
}

/**
 * Vista para consultar estadísticas de órdenes (ADM-002).
 */
export function OrderStatistics() {
    const [startDate, setStartDate] = useState("");
    const [endDate, setEndDate] = useState("");

    const selectedStartDate = useMemo(
        () => startDate
            ? new Date(`${startDate}T00:00:00`)
            : null,
        [startDate]
    );

    const selectedEndDate = useMemo(
        () => endDate
            ? new Date(`${endDate}T00:00:00`)
            : null,
        [endDate]
    );

    const [statistics, setStatistics] =
        useState<OrderStatisticsDto | null>(null);

    const [fieldErrors, setFieldErrors] =
        useState<DateFieldErrors>({});

    const [errorMessage, setErrorMessage] = useState<string | null>(null);
    const [isLoading, setIsLoading] = useState(false);
    const [isExporting, setIsExporting] = useState(false);

    const [isStartCalendarOpen, setIsStartCalendarOpen] = useState(false);
    const [isEndCalendarOpen, setIsEndCalendarOpen] = useState(false);

    const hasOrders = statistics !== null && (
        statistics.ordersByStatus.length > 0 ||
        statistics.ordersByTechnician.length > 0
    );

    /**
     * Valida las fechas obligatorias y el orden del período.
     */
    function ValidateDates(): DateFieldErrors {
        const errors: DateFieldErrors = {};

        if (!startDate) {
            errors.startDate = "Debe completar el campo Fecha de inicio.";
        }

        if (!endDate) {
            errors.endDate = "Debe completar el campo Fecha de término.";
        }

        if (
            startDate &&
            endDate &&
            startDate > endDate
        ) {
            errors.endDate =
                "La fecha de inicio no puede ser posterior a la fecha de término.";
        }

        return errors;
    }

    /**
     * Actualiza la fecha inicial y descarta resultados anteriores.
     */
    function HandleStartDateChange(value: string) {
        setStartDate(value);
        setStatistics(null);
        setFieldErrors({});
        setErrorMessage(null);
    }

    /**
     * Actualiza la fecha final y descarta resultados anteriores.
     */
    function HandleEndDateChange(value: string) {
        setEndDate(value);
        setStatistics(null);
        setFieldErrors({});
        setErrorMessage(null);
    }

    /**
     * Consulta las estadísticas correspondientes al período seleccionado.
     */
    async function HandleSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();

        setFieldErrors({});
        setErrorMessage(null);
        setStatistics(null);

        const errors = ValidateDates();

        if (Object.keys(errors).length > 0) {
            setFieldErrors(errors);
            return;
        }

        setIsLoading(true);

        try {
            const response = await GetOrderStatistics(startDate, endDate);
            setStatistics(response);

            const hasResults =
                response.ordersByStatus.length > 0 ||
                response.ordersByTechnician.length > 0;

            if (!hasResults) {
                setErrorMessage(
                    "No existen órdenes registradas en el rango de fechas seleccionado."
                );
            }
        } catch (error) {
            await ShowError(GetErrorMessage(error));
        } finally {
            setIsLoading(false);
        }
    }

    /**
     * Descarga el PDF de las estadísticas consultadas.
     */
    async function HandleExportPdf() {
        if (!statistics || !hasOrders) {
            return;
        }

        setIsExporting(true);

        try {
            const pdf = await ExportOrderStatisticsPdf(startDate, endDate);
            const fileUrl = URL.createObjectURL(pdf);
            const link = document.createElement("a");

            link.href = fileUrl;
            link.download =
                `estadisticas-ordenes-${startDate.replace(/-/g, "")}-${endDate.replace(/-/g, "")}.pdf`;

            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);

            window.setTimeout(() => {
                URL.revokeObjectURL(fileUrl);
            }, 1000);

            await ShowSuccessToast(
                "PDF generado y descargado correctamente."
            );
        } catch (error) {
            await ShowError(GetErrorMessage(error));
        } finally {
            setIsExporting(false);
        }
    }

    return (
        <div className="formPage orderStatisticsPage">
            <main className="formPage__content orderStatisticsPage__content">
                <header className="orderStatisticsPage__header">
                    <h1 className="formPage__title">
                        Estadísticas de órdenes
                    </h1>

                    <p className="formPage__subtitle">
                        Consulta las estadísticas de órdenes de reparación
                        dentro de un rango de fechas.
                    </p>
                </header>

                <section className="orderStatisticsPage__filter">
                    <div className="orderStatisticsPage__sectionHeader">
                        <h2 className="orderStatisticsPage__sectionTitle">
                            Período de consulta
                        </h2>

                        <HelpTooltip
                            label="Período de consulta"
                            text="Las estadísticas consideran la fecha de recepción de las órdenes de reparación."
                        />
                    </div>

                    <form
                        className="orderStatisticsPage__form"
                        onSubmit={HandleSubmit}
                        noValidate
                    >
                        <div className="orderStatisticsPage__dateGrid">
                            {/* Fecha de inicio */}
                            <div className="formPage__field">
                                <label
                                    className="formPage__label"
                                    htmlFor="statisticsStartDate"
                                >
                                    Fecha de inicio
                                </label>

                                <div className="orderStatisticsPage__datePickerControl">
                                    <DatePicker
                                        id="statisticsStartDate"
                                        selected={selectedStartDate}
                                        onChange={(date: Date | null) => {
                                            HandleStartDateChange(
                                                date
                                                    ? FormatDateToInputValue(date)
                                                    : ""
                                            );
                                            setIsStartCalendarOpen(false);
                                        }}
                                        dateFormat="dd/MM/yyyy"
                                        locale="es"
                                        placeholderText="dd/mm/aaaa"
                                        autoComplete="off"
                                        disabled={isLoading || isExporting}
                                        open={isStartCalendarOpen}
                                        popperPlacement="bottom-end"
                                        preventOpenOnFocus
                                        onClickOutside={() =>
                                            setIsStartCalendarOpen(false)
                                        }
                                        className={
                                            "formPage__input" +
                                            (fieldErrors.startDate
                                                ? " formPage__input--invalid"
                                                : "")
                                        }
                                        aria-invalid={
                                            fieldErrors.startDate
                                                ? "true"
                                                : "false"
                                        }
                                        aria-describedby={
                                            fieldErrors.startDate
                                                ? "statisticsStartDateError"
                                                : undefined
                                        }
                                    />

                                    <button
                                        type="button"
                                        className="orderStatisticsPage__calendarButton"
                                        aria-label="Abrir calendario de fecha de inicio"
                                        aria-expanded={isStartCalendarOpen}
                                        onClick={() => {
                                            setIsEndCalendarOpen(false);
                                            setIsStartCalendarOpen((previous) => !previous);
                                        }}
                                    >
                                        <svg
                                            viewBox="0 0 24 24"
                                            width="20"
                                            height="20"
                                            fill="none"
                                            stroke="currentColor"
                                            strokeWidth="2"
                                            strokeLinecap="round"
                                            strokeLinejoin="round"
                                            aria-hidden="true"
                                        >
                                            <rect
                                                x="3"
                                                y="5"
                                                width="18"
                                                height="16"
                                                rx="2"
                                            />
                                            <path d="M16 3v4M8 3v4M3 11h18" />
                                        </svg>
                                    </button>
                                </div>

                                {fieldErrors.startDate && (
                                    <p
                                        id="statisticsStartDateError"
                                        className="formPage__fieldError"
                                        role="alert"
                                    >
                                        {fieldErrors.startDate}
                                    </p>
                                )}
                            </div>

                            {/* Fecha de término */}
                            <div className="formPage__field">
                                <label
                                    className="formPage__label"
                                    htmlFor="statisticsEndDate"
                                >
                                    Fecha de término
                                </label>

                                <div className="orderStatisticsPage__datePickerControl">
                                    <DatePicker
                                        id="statisticsEndDate"
                                        selected={selectedEndDate}
                                        onChange={(date: Date | null) => {
                                            HandleEndDateChange(
                                                date
                                                    ? FormatDateToInputValue(date)
                                                    : ""
                                            );
                                            setIsEndCalendarOpen(false);
                                        }}
                                        dateFormat="dd/MM/yyyy"
                                        locale="es"
                                        placeholderText="dd/mm/aaaa"
                                        autoComplete="off"
                                        disabled={isLoading || isExporting}
                                        open={isEndCalendarOpen}
                                        popperPlacement="bottom-end"
                                        preventOpenOnFocus
                                        onClickOutside={() =>
                                            setIsEndCalendarOpen(false)
                                        }
                                        className={
                                            "formPage__input" +
                                            (fieldErrors.endDate
                                                ? " formPage__input--invalid"
                                                : "")
                                        }
                                        aria-invalid={
                                            fieldErrors.endDate
                                                ? "true"
                                                : "false"
                                        }
                                        aria-describedby={
                                            fieldErrors.endDate
                                                ? "statisticsEndDateError"
                                                : undefined
                                        }
                                    />

                                    <button
                                        type="button"
                                        className="orderStatisticsPage__calendarButton"
                                        aria-label="Abrir calendario de fecha de término"
                                        aria-expanded={isEndCalendarOpen}
                                        onClick={() => {
                                            setIsStartCalendarOpen(false);
                                            setIsEndCalendarOpen((previous) => !previous);
                                        }}
                                    >
                                        <svg
                                            viewBox="0 0 24 24"
                                            width="20"
                                            height="20"
                                            fill="none"
                                            stroke="currentColor"
                                            strokeWidth="2"
                                            strokeLinecap="round"
                                            strokeLinejoin="round"
                                            aria-hidden="true"
                                        >
                                            <rect
                                                x="3"
                                                y="5"
                                                width="18"
                                                height="16"
                                                rx="2"
                                            />
                                            <path d="M16 3v4M8 3v4M3 11h18" />
                                        </svg>
                                    </button>
                                </div>

                                {fieldErrors.endDate && (
                                    <p
                                        id="statisticsEndDateError"
                                        className="formPage__fieldError"
                                        role="alert"
                                    >
                                        {fieldErrors.endDate}
                                    </p>
                                )}
                            </div>
                        </div>

                        <button
                            type="submit"
                            className="formPage__button"
                            disabled={isLoading || isExporting}
                        >
                            {isLoading
                                ? "Consultando..."
                                : "Consultar estadísticas"}
                        </button>
                    </form>
                </section>

                {errorMessage && (
                    <p className="formPage__error" role="alert">
                        {errorMessage}
                    </p>
                )}

                {statistics && hasOrders && (
                    <div className="orderStatisticsPage__results">
                        <section className="orderStatisticsPage__resultSection">
                            <h2 className="orderStatisticsPage__sectionTitle">
                                Órdenes por estado
                            </h2>

                            {statistics.ordersByStatus.length === 0 ? (
                                <p className="orderStatisticsPage__empty">
                                    No hay órdenes para mostrar en esta sección.
                                </p>
                            ) : (
                                <div className="orderStatisticsPage__tableWrapper">
                                    <table className="orderStatisticsPage__table">
                                        <thead>
                                            <tr>
                                                <th>Estado</th>
                                                <th>Cantidad</th>
                                            </tr>
                                        </thead>

                                        <tbody>
                                            {statistics.ordersByStatus.map((item) => (
                                                <tr key={item.status}>
                                                    <td>{item.status}</td>
                                                    <td>{item.quantity}</td>
                                                </tr>
                                            ))}
                                        </tbody>
                                    </table>
                                </div>
                            )}
                        </section>

                        <section className="orderStatisticsPage__resultSection">
                            <div className="orderStatisticsPage__sectionHeader">
                                <h2 className="orderStatisticsPage__sectionTitle">
                                    Órdenes por técnico responsable
                                </h2>

                                <HelpTooltip
                                    label="Técnico responsable"
                                    text="Corresponde al técnico que abrió la orden para realizar el diagnóstico. Las órdenes sin técnico responsable se agrupan como Sin asignar."
                                />
                            </div>

                            {statistics.ordersByTechnician.length === 0 ? (
                                <p className="orderStatisticsPage__empty">
                                    No hay órdenes para mostrar en esta sección.
                                </p>
                            ) : (
                                <div className="orderStatisticsPage__tableWrapper">
                                    <table className="orderStatisticsPage__table">
                                        <thead>
                                            <tr>
                                                <th>Técnico responsable</th>
                                                <th>Cantidad</th>
                                            </tr>
                                        </thead>

                                        <tbody>
                                            {statistics.ordersByTechnician.map((item) => (
                                                <tr
                                                    key={
                                                        item.technicianId ??
                                                        "unassigned"
                                                    }
                                                >
                                                    <td>{item.technicianName}</td>
                                                    <td>{item.quantity}</td>
                                                </tr>
                                            ))}
                                        </tbody>
                                    </table>
                                </div>
                            )}
                        </section>
                        
                        <section className="orderStatisticsPage__resultSection">
                            <h2 className="orderStatisticsPage__sectionTitle">
                                Presupuestos aprobados y rechazados
                            </h2>

                            <div className="orderStatisticsPage__tableWrapper">
                                <table className="orderStatisticsPage__table">
                                    <thead>
                                        <tr>
                                            <th>Decisión</th>
                                            <th>Cantidad</th>
                                        </tr>
                                    </thead>

                                    <tbody>
                                        <tr>
                                            <td>Aprobados</td>
                                            <td>{statistics.approvedBudgets}</td>
                                        </tr>
                                        <tr>
                                            <td>Rechazados</td>
                                            <td>{statistics.rejectedBudgets}</td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                        </section>

                        <section className="orderStatisticsPage__resultSection">
                            <h2 className="orderStatisticsPage__sectionTitle">
                                Tiempo promedio de atención
                            </h2>

                            <p className="orderStatisticsPage__empty">
                                {statistics.averageAttentionTimeDays !== null
                                    ? `${statistics.averageAttentionTimeDays.toLocaleString(
                                        "es-CL",
                                        {
                                            minimumFractionDigits: 1,
                                            maximumFractionDigits: 1
                                        }
                                    )} días corridos`
                                    : "No existen órdenes entregadas en el rango de fechas seleccionado"}
                            </p>
                        </section>

                        <section className="orderStatisticsPage__resultSection">
                            <h2 className="orderStatisticsPage__sectionTitle">
                                Monto total facturado
                            </h2>

                            <p className="orderStatisticsPage__metricValue">
                                {statistics.totalInvoiced.toLocaleString(
                                    "es-CL",
                                    {
                                        style: "currency",
                                        currency: "CLP",
                                        maximumFractionDigits: 0
                                    }
                                )}
                            </p>
                        </section>

                        <button
                            type="button"
                            className="orderStatisticsPage__exportButton"
                            onClick={HandleExportPdf}
                            disabled={isExporting || isLoading}
                        >
                            {isExporting
                                ? "Generando PDF..."
                                : "Exportar resultado a PDF"}
                        </button>
                    </div>
                )}
            </main>
        </div>
    );
}

/**
 * Convierte cualquier error en un mensaje para el usuario.
 */
function GetErrorMessage(error: unknown): string {
    if (error instanceof ApiError) {
        return error.message;
    }

    if (error instanceof Error && !(error instanceof TypeError)) {
        return error.message;
    }

    return CONNECTION_ERROR_MESSAGE;
}
