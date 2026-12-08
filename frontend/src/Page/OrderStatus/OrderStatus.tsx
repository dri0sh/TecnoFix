import { useEffect, useState, type FormEvent } from "react";
import {
    GetOrdersForStatusUpdate,
    RegisterOrderProgress,
    MarkOrderReadyForPickup
} from "../../Api/Order";
import { ApiError } from "../../Api/Client";
import type { OrderStatusListItemDto } from "../../Types/OrderType";
import {
    ConfirmAction,
    ShowSuccessToast,
    ShowError,
    ShowWarning
} from "../../Utils/Alert";
import { HelpTooltip } from "../../Components/HelpTooltip";
import { LuChevronDown } from "react-icons/lu";
import "../ChangePassword/ChangePassword.css";
import "./OrderStatus.css";

// Las dos acciones que puede hacer el técnico sobre una orden En reparación
type StatusAction = "progress" | "readyForPickup";

// Opciones del filtro por estado; por defecto se ven todas las órdenes
const ALL_STATUSES = "Todas";
const STATUS_FILTERS = [
    ALL_STATUSES,
    "Recibida",
    "En diagnóstico",
    "Presupuestada",
    "En reparación",
    "Lista para retiro",
    "Entregada",
    "Rechazada"
];

// Largo máximo del comentario (el mismo del backend)
const MAX_COMMENT_LENGTH = 500;

const CONNECTION_ERROR_MESSAGE =
    "No se pudo conectar con el servidor. Intenta nuevamente.";

/**
 * Actualizar el estado de las órdenes (ORD-004).
 * Muestra todas las órdenes con su técnico responsable. En las órdenes En reparación,
 * el formulario se abre dentro de la misma tarjeta para registrar un avance
 * o pasar la orden a Lista para retiro.
 */
export function OrderStatus() {
    const [orders, setOrders] = useState<OrderStatusListItemDto[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [errorMessage, setErrorMessage] = useState<string | null>(null);
    const [statusFilter, setStatusFilter] = useState(ALL_STATUSES);

    // Orden que tiene el formulario abierto
    const [openOrderId, setOpenOrderId] = useState<number | null>(null);
    const [action, setAction] = useState<StatusAction>("progress");
    const [comment, setComment] = useState("");
    const [commentError, setCommentError] = useState<string | null>(null);
    const [isSubmitting, setIsSubmitting] = useState(false);

    useEffect(() => {
        LoadOrders();
    }, []);

    async function LoadOrders() {
        setIsLoading(true);

        try {
            // Se muestran por fecha de recepción, igual que en ORD-002
            const response = await GetOrdersForStatusUpdate();
            setOrders(response);
            setErrorMessage(null);
        } catch (error) {
            setErrorMessage(GetErrorMessage(error));
        } finally {
            setIsLoading(false);
        }
    }

    // Órdenes que se muestran según el filtro elegido
    const visibleOrders = statusFilter === ALL_STATUSES
        ? orders
        : orders.filter((order) => order.status === statusFilter);

    function OpenForm(orderId: number) {
        setOpenOrderId(orderId);
        setAction("progress");
        setComment("");
        setCommentError(null);
    }

    function CloseForm() {
        setOpenOrderId(null);
        setComment("");
        setCommentError(null);
    }

    function GetEmptyCommentMessage(selectedAction: StatusAction): string {
        return selectedAction === "progress"
            ? "Debe ingresar un comentario del avance"
            : "Debe ingresar un comentario";
    }

    async function HandleSubmit(event: FormEvent<HTMLFormElement>, order: OrderStatusListItemDto) {
        event.preventDefault();

        // 1. El comentario es obligatorio
        const cleanComment = comment.trim();

        if (cleanComment === "") {
            setCommentError(GetEmptyCommentMessage(action));
            return;
        }

        // 2. Confirmación antes de guardar (NF01)
        const isReadyForPickup = action === "readyForPickup";

        const confirmed = await ConfirmAction(
            isReadyForPickup
                ? "La orden pasará a Lista para retiro y se enviará un correo al cliente con el reporte."
                : "Se registrará el avance en la bitácora de la orden.",
            {
                "Número de orden": order.orderNumber,
                "Cliente": order.clientName,
                "Equipo": `${order.equipmentType} - ${order.brandModel}`,
                "Acción": isReadyForPickup ? "Pasar a Lista para retiro" : "Registrar avance",
                "Comentario": cleanComment
            }
        );

        if (!confirmed) return;

        // 3. Se envía al servidor
        setIsSubmitting(true);

        try {
            const response = isReadyForPickup
                ? await MarkOrderReadyForPickup(order.id, cleanComment)
                : await RegisterOrderProgress(order.id, cleanComment);

            CloseForm();
            await LoadOrders();

            // Si el correo no se pudo enviar, el estado igual se guardó
            if (isReadyForPickup && !response.emailSent) {
                await ShowWarning(response.message);
            } else {
                await ShowSuccessToast(response.message);
            }
        } catch (error) {
            if (error instanceof ApiError && error.fieldErrors.comment) {
                setCommentError(error.fieldErrors.comment);
            } else {
                await ShowError(GetErrorMessage(error));
            }
        } finally {
            setIsSubmitting(false);
        }
    }

    return (
        <div className="formPage orderStatusPage">
            <main className="formPage__content orderStatusPage__content">
                <h1 className="formPage__title">Actualizar estado de órdenes</h1>

                <p className="formPage__subtitle">
                    Registra los avances de las órdenes En reparación o pásalas a Lista para retiro
                    cuando el trabajo esté terminado.
                </p>

                {errorMessage && (
                    <p className="formPage__error" role="alert">
                        {errorMessage}
                    </p>
                )}

                <div className="formPage__field orderStatusPage__filter">
                    <label className="formPage__label" htmlFor="statusFilter">
                        Estado
                    </label>

                    <div className="formPage__control formPage__control--select">
                        <select
                            id="statusFilter"
                            className="formPage__input formPage__select"
                            value={statusFilter}
                            onChange={(event) => {
                                setStatusFilter(event.target.value);
                                CloseForm();
                            }}
                        >
                            {STATUS_FILTERS.map((status) => (
                                <option key={status} value={status}>
                                    {status}
                                </option>
                            ))}
                        </select>

                        <LuChevronDown className="formPage__selectArrow" aria-hidden="true" />

                        <HelpTooltip
                            label="Estado"
                            text="Filtra las órdenes por estado. Solo las órdenes En reparación se pueden actualizar."
                        />
                    </div>
                </div>

                {isLoading ? (
                    <p>Cargando órdenes...</p>
                ) : visibleOrders.length === 0 ? (
                    <p className="orderStatusPage__empty">
                        {statusFilter === ALL_STATUSES
                            ? "No hay órdenes registradas."
                            : `No hay órdenes en estado ${statusFilter}.`}
                    </p>
                ) : (
                    <div className="orderStatusPage__orderList">
                        {visibleOrders.map((order) => {
                            const isOpen = openOrderId === order.id;

                            return (
                                <article className="orderStatusPage__order" key={order.id}>
                                    <div className="orderStatusPage__orderHeader">
                                        <div className="orderStatusPage__orderInfo">
                                            <h3>Orden #{order.orderNumber}</h3>

                                            <p>
                                                <strong>Cliente:</strong> {order.clientName}
                                            </p>

                                            <p>
                                                <strong>Equipo:</strong> {order.equipmentType} - {order.brandModel}
                                            </p>

                                            <p>
                                                <strong>Falla reportada:</strong> {order.reportedFault}
                                            </p>

                                            <p>
                                                <strong>Técnico responsable:</strong> {order.responsibleTechnician}
                                            </p>

                                            <span className="orderStatusPage__status">{order.status}</span>
                                        </div>

                                        {order.canUpdate && !isOpen && (
                                            <button
                                                type="button"
                                                className="orderStatusPage__openButton"
                                                onClick={() => OpenForm(order.id)}
                                                disabled={isSubmitting}
                                            >
                                                Actualizar estado
                                            </button>
                                        )}
                                    </div>

                                    {isOpen && (
                                        <form
                                            className="orderStatusPage__form"
                                            onSubmit={(event) => HandleSubmit(event, order)}
                                            noValidate
                                        >
                                            <fieldset className="orderStatusPage__actions">
                                                <legend className="orderStatusPage__actionsTitle">
                                                    ¿Qué deseas hacer?
                                                </legend>

                                                <label className="orderStatusPage__action">
                                                    <input
                                                        type="radio"
                                                        name={`action-${order.id}`}
                                                        checked={action === "progress"}
                                                        onChange={() => {
                                                            setAction("progress");
                                                            setCommentError(null);
                                                        }}
                                                    />
                                                    <span>
                                                        <strong>Registrar avance</strong>
                                                        <small>La orden sigue En reparación.</small>
                                                    </span>
                                                </label>

                                                <label className="orderStatusPage__action">
                                                    <input
                                                        type="radio"
                                                        name={`action-${order.id}`}
                                                        checked={action === "readyForPickup"}
                                                        onChange={() => {
                                                            setAction("readyForPickup");
                                                            setCommentError(null);
                                                        }}
                                                    />
                                                    <span>
                                                        <strong>Pasar a Lista para retiro</strong>
                                                        <small>Se envía un correo al cliente con el reporte.</small>
                                                    </span>
                                                </label>
                                            </fieldset>

                                            <div className="formPage__field">
                                                <label className="formPage__label" htmlFor={`comment-${order.id}`}>
                                                    Comentario
                                                </label>

                                                <div className="formPage__control formPage__control--textarea">
                                                    <textarea
                                                        id={`comment-${order.id}`}
                                                        className={
                                                            "formPage__input formPage__textarea" +
                                                            (commentError ? " formPage__input--invalid" : "")
                                                        }
                                                        value={comment}
                                                        onChange={(event) => {
                                                            const value = event.target.value;
                                                            setComment(value);

                                                            if (commentError && value.trim() !== "") {
                                                                setCommentError(null);
                                                            }
                                                        }}
                                                        placeholder={
                                                            action === "progress"
                                                                ? "Ej.: Se reemplazó la pantalla, falta probar."
                                                                : "Ej.: Reparación terminada. Equipo probado y funcionando."
                                                        }
                                                        maxLength={MAX_COMMENT_LENGTH}
                                                        rows={4}
                                                        aria-invalid={Boolean(commentError)}
                                                    />

                                                    <HelpTooltip
                                                        label="Comentario"
                                                        text="Describe el trabajo realizado. Queda en la bitácora de la orden y el cliente lo ve en su seguimiento."
                                                    />
                                                </div>

                                                <p className="orderStatusPage__counter">
                                                    {comment.length}/{MAX_COMMENT_LENGTH}
                                                </p>

                                                {commentError && (
                                                    <p className="formPage__fieldError" role="alert">
                                                        {commentError}
                                                    </p>
                                                )}
                                            </div>

                                            <div className="orderStatusPage__formButtons">
                                                <button
                                                    type="button"
                                                    className="orderStatusPage__cancelButton"
                                                    onClick={CloseForm}
                                                    disabled={isSubmitting}
                                                >
                                                    Cancelar
                                                </button>

                                                <button
                                                    type="submit"
                                                    className="orderStatusPage__saveButton"
                                                    disabled={isSubmitting}
                                                >
                                                    {isSubmitting ? "Guardando..." : "Guardar"}
                                                </button>
                                            </div>
                                        </form>
                                    )}
                                </article>
                            );
                        })}
                    </div>
                )}
            </main>
        </div>
    );
}

function GetErrorMessage(error: unknown): string {
    if (error instanceof Error && !(error instanceof TypeError)) {
        return error.message;
    }

    return CONNECTION_ERROR_MESSAGE;
}
