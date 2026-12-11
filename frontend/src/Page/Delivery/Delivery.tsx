
import { useEffect, useState, type FormEvent } from "react";
import {
    GetOrdersForDelivery,
    RegisterOrderDelivery
} from "../../Api/Order";
import { ApiError } from "../../Api/Client";
import type {
    RepairOrderDeliveryListDto
} from "../../Types/OrderType";
import {
    ConfirmAction,
    ShowSuccessToast,
    ShowError
} from "../../Utils/Alert";
import { HelpTooltip } from "../../Components/HelpTooltip";
import "../ChangePassword/ChangePassword.css";
import "./Delivery.css";

const MAX_DELIVERED_TO_LENGTH = 150;
const MAX_OBSERVATIONS_LENGTH = 500;

const CONNECTION_ERROR_MESSAGE =
    "No se pudo conectar con el servidor. Intenta nuevamente.";

/**
 * Registrar la entrega de equipos (ORD-006).
 * Muestra las órdenes Lista para retiro o Rechazadas
 * y permite registrar quién recibe el equipo.
 */
export function Delivery() {
    const [orders, setOrders] = useState<RepairOrderDeliveryListDto[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [errorMessage, setErrorMessage] = useState<string | null>(null);

    const [openOrderId, setOpenOrderId] = useState<number | null>(null);
    const [deliveredTo, setDeliveredTo] = useState("");
    const [deliveryObservations, setDeliveryObservations] = useState("");

    const [deliveredToError, setDeliveredToError] = useState<string | null>(null);
    const [isSubmitting, setIsSubmitting] = useState(false);

    useEffect(() => {
        LoadOrders();
    }, []);

    async function LoadOrders() {
        setIsLoading(true);

        try {
            const response = await GetOrdersForDelivery();
            setOrders(response);
            setErrorMessage(null);
        } catch (error) {
            setErrorMessage(GetErrorMessage(error));
        } finally {
            setIsLoading(false);
        }
    }

    function OpenForm(orderId: number) {
        setOpenOrderId(orderId);
        setDeliveredTo("");
        setDeliveryObservations("");
        setDeliveredToError(null);
    }

    function CloseForm() {
        setOpenOrderId(null);
        setDeliveredTo("");
        setDeliveryObservations("");
        setDeliveredToError(null);
    }

    async function HandleSubmit(
        event: FormEvent<HTMLFormElement>,
        order: RepairOrderDeliveryListDto
    ) {
        event.preventDefault();

        const cleanDeliveredTo = deliveredTo.trim();
        const cleanObservations = deliveryObservations.trim();

        // La persona que recibe el equipo es obligatoria
        if (cleanDeliveredTo === "") {
            setDeliveredToError("Debe ingresar quién recibe el equipo.");
            return;
        }

        if (cleanDeliveredTo.length > MAX_DELIVERED_TO_LENGTH) {
            setDeliveredToError("El nombre no puede superar los 150 caracteres.");
            return;
        }

        if (cleanObservations.length > MAX_OBSERVATIONS_LENGTH) {
            await ShowError("Las observaciones no pueden superar los 500 caracteres.");
            return;
        }

        // Confirmación antes de registrar la entrega
        const confirmed = await ConfirmAction(
            "Se registrará la entrega del equipo y la orden pasará a Entregada.",
            {
                "Número de orden": order.orderNumber,
                "Cliente": order.clientName,
                "Equipo": `${order.equipmentType} - ${order.brandModel}`,
                "Estado actual": order.status,
                "Recibido por": cleanDeliveredTo,
                "Observaciones": cleanObservations || "Sin observaciones"
            }
        );

        if (!confirmed) return;

        setIsSubmitting(true);

        try {
            const response = await RegisterOrderDelivery(order.id, {
                deliveredTo: cleanDeliveredTo,
                deliveryObservations: cleanObservations || null
            });

            CloseForm();
            await LoadOrders();

            await ShowSuccessToast(response.message);
        } catch (error) {
            if (error instanceof ApiError && error.fieldErrors.deliveredTo) {
                setDeliveredToError(error.fieldErrors.deliveredTo);
            } else {
                await ShowError(GetErrorMessage(error));
            }
        } finally {
            setIsSubmitting(false);
        }
    }

    return (
        <div className="formPage deliveryPage">
            <main className="formPage__content deliveryPage__content">
                <h1 className="formPage__title">Registrar entrega de equipos</h1>

                <p className="formPage__subtitle">
                    
                </p>

                {errorMessage && (
                    <p className="formPage__error" role="alert">
                        {errorMessage}
                    </p>
                )}

                {isLoading ? (
                    <p>Cargando órdenes...</p>
                ) : orders.length === 0 ? (
                    <p className="deliveryPage__empty">
                        No hay órdenes pendientes de entrega.
                    </p>
                ) : (
                    <div className="deliveryPage__orderList">
                        {orders.map((order) => {
                            const isOpen = openOrderId === order.id;

                            return (
                                <article className="deliveryPage__order" key={order.id}>
                                    <div className="deliveryPage__orderHeader">
                                        <div className="deliveryPage__orderInfo">
                                            <h3>Orden #{order.orderNumber}</h3>

                                            <p>
                                                <strong>Cliente:</strong> {order.clientName}
                                            </p>

                                            <p>
                                                <strong>Equipo:</strong> {order.equipmentType} - {order.brandModel}
                                            </p>

                                            <span className="deliveryPage__status">
                                                {order.status}
                                            </span>
                                        </div>

                                        {!isOpen && (
                                            <button
                                                type="button"
                                                className="deliveryPage__openButton"
                                                onClick={() => OpenForm(order.id)}
                                                disabled={isSubmitting}
                                            >
                                                Registrar entrega
                                            </button>
                                        )}
                                    </div>

                                    {isOpen && (
                                        <form
                                            className="deliveryPage__form"
                                            onSubmit={(event) => HandleSubmit(event, order)}
                                            noValidate
                                        >
                                            <div className="formPage__field">
                                                <label
                                                    className="formPage__label"
                                                    htmlFor={`deliveredTo-${order.id}`}
                                                >
                                                    Recibido por
                                                </label>

                                                <div className="formPage__control">
                                                    <input
                                                        id={`deliveredTo-${order.id}`}
                                                        type="text"
                                                        className={
                                                            "formPage__input" +
                                                            (deliveredToError ? " formPage__input--invalid" : "")
                                                        }
                                                        value={deliveredTo}
                                                        onChange={(event) => {
                                                            setDeliveredTo(event.target.value);

                                                            if (deliveredToError && event.target.value.trim() !== "") {
                                                                setDeliveredToError(null);
                                                            }
                                                        }}
                                                        placeholder="Nombre de quien recibe el equipo"
                                                        maxLength={MAX_DELIVERED_TO_LENGTH}
                                                        aria-invalid={Boolean(deliveredToError)}
                                                    />

                                                    <HelpTooltip
                                                        label="Recibido por"
                                                        text="Ingresa el nombre de la persona que recibe físicamente el equipo."
                                                    />
                                                </div>

                                                {deliveredToError && (
                                                    <p className="formPage__fieldError" role="alert">
                                                        {deliveredToError}
                                                    </p>
                                                )}
                                            </div>

                                            <div className="formPage__field">
                                                <label
                                                    className="formPage__label"
                                                    htmlFor={`observations-${order.id}`}
                                                >
                                                    Observaciones (opcional)
                                                </label>

                                                <div className="formPage__control formPage__control--textarea">
                                                    <textarea
                                                        id={`observations-${order.id}`}
                                                        className="formPage__input formPage__textarea"
                                                        value={deliveryObservations}
                                                        onChange={(event) => setDeliveryObservations(event.target.value)}
                                                        placeholder="Ej.: Equipo entregado junto con su cargador."
                                                        maxLength={MAX_OBSERVATIONS_LENGTH}
                                                        rows={4}
                                                    />

                                                    <HelpTooltip
                                                        label="Observaciones"
                                                        text="Puedes registrar detalles adicionales de la entrega. Este campo es opcional."
                                                    />
                                                </div>

                                                <p className="deliveryPage__counter">
                                                    {deliveryObservations.length}/{MAX_OBSERVATIONS_LENGTH}
                                                </p>
                                            </div>

                                            <div className="deliveryPage__formButtons">
                                                <button
                                                    type="button"
                                                    className="deliveryPage__cancelButton"
                                                    onClick={CloseForm}
                                                    disabled={isSubmitting}
                                                >
                                                    Cancelar
                                                </button>

                                                <button
                                                    type="submit"
                                                    className="deliveryPage__saveButton"
                                                    disabled={isSubmitting}
                                                >
                                                    {isSubmitting ? "Registrando..." : "Confirmar entrega"}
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
