import { useState } from "react";
import { LuCheck, LuX } from "react-icons/lu";
import { DecideBudget } from "../Api/Order";
import type { OrderStatusCode } from "../Types/OrderType";
import { ConfirmAction, ShowSuccessToast } from "../Utils/Alert";
import { HelpTooltip } from "./HelpTooltip";
import "./BudgetDecision.css";

const CONNECTION_ERROR_MESSAGE = "No se pudo conectar con el servidor. Intenta nuevamente.";

// Tamaño en píxeles de los íconos del componente
const ICON_SIZE = 18;

// Estados a los que solo se llega si el cliente aprobó el presupuesto
const APPROVED_STATUSES: OrderStatusCode[] = ["InRepair", "ReadyForPickup", "Delivered"];

interface BudgetDecisionProps {
    /** Identificador de la orden. */
    orderId: number;

    /** Estado actual de la orden. */
    statusCode: OrderStatusCode;

    /** Se ejecuta después de decidir, para recargar el seguimiento. */
    onFinished: () => void;
}

/**
 * Botones para aprobar o rechazar el presupuesto de una orden (ORD-003).
 * Solo se muestran si la orden está «Presupuestada». Si ya se decidió,
 * se muestra la decisión, porque esta no se puede modificar.
 */
export function BudgetDecision({ orderId, statusCode, onFinished }: BudgetDecisionProps) {
    const [isSending, setIsSending] = useState(false);
    const [errorMessage, setErrorMessage] = useState<string | null>(null);

    /** Pide confirmación (NF01) y registra la decisión del cliente. */
    async function HandleDecision(approve: boolean) {
        const confirmed = await ConfirmAction(
            approve
                ? "Se aprobará el presupuesto y tu equipo pasará a reparación. Esta decisión no se puede modificar."
                : "Se rechazará el presupuesto y tu equipo quedará disponible para retiro sin reparar. Esta decisión no se puede modificar."
        );

        if (!confirmed) return;

        setIsSending(true);
        setErrorMessage(null);

        try {
            const response = await DecideBudget(orderId, approve);
            void ShowSuccessToast(response.message);
        } catch (error: unknown) {
            setErrorMessage(GetErrorMessage(error));
        } finally {
            setIsSending(false);
        }

        // Se recarga la orden para mostrar su estado real (también si hubo error)
        onFinished();
    }

    // Presupuesto ya decidido: se informa la decisión sin botones
    if (statusCode === "Rejected" || APPROVED_STATUSES.includes(statusCode)) {
        const isRejected = statusCode === "Rejected";

        return (
            <div className="budgetDecision">
                {errorMessage && (
                    <p className="budgetDecision__error" role="alert">{errorMessage}</p>
                )}

                <p className={"budgetDecision__result" + (isRejected ? " budgetDecision__result--rejected" : "")}>
                    {isRejected ? <LuX size={ICON_SIZE} aria-hidden="true" /> : <LuCheck size={ICON_SIZE} aria-hidden="true" />}
                    {isRejected ? "Rechazaste este presupuesto" : "Aprobaste este presupuesto"}
                </p>
            </div>
        );
    }

    // Cualquier otro estado distinto de «Presupuestada» no permite decidir
    if (statusCode !== "Budgeted") return null;

    return (
        <div className="budgetDecision">
            {errorMessage && (
                <p className="budgetDecision__error" role="alert">{errorMessage}</p>
            )}

            <div className="budgetDecision__question">
                <p>¿Deseas aprobar este presupuesto?</p>

                <HelpTooltip
                    label="Aprobar o rechazar"
                    text="Si apruebas, el técnico repara tu equipo. Si rechazas, puedes retirarlo sin reparar. La decisión no se puede cambiar."
                />
            </div>

            <div className="budgetDecision__actions">
                <button
                    type="button"
                    className="budgetDecision__button budgetDecision__button--secondary"
                    disabled={isSending}
                    onClick={() => HandleDecision(false)}
                >
                    <LuX size={ICON_SIZE} aria-hidden="true" />
                    Rechazar
                </button>

                <button
                    type="button"
                    className="budgetDecision__button"
                    disabled={isSending}
                    onClick={() => HandleDecision(true)}
                >
                    <LuCheck size={ICON_SIZE} aria-hidden="true" />
                    Aprobar
                </button>
            </div>
        </div>
    );
}

/** Convierte cualquier error en un mensaje para el usuario. */
function GetErrorMessage(error: unknown): string {
    // Un TypeError significa que no hubo conexión con el servidor
    if (error instanceof Error && !(error instanceof TypeError)) {
        return error.message;
    }

    return CONNECTION_ERROR_MESSAGE;
}