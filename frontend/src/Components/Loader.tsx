import "./Loader.css";

interface LoaderProps {
    message: string;
}

/**
 * Pantalla de carga con animación, centrada en la pantalla.
 * Se usa mientras el sistema confirma la sesión al ingresar.
 */
export function Loader({ message }: LoaderProps) {
    return (
        <div className="loader" role="status" aria-live="polite">
            <div className="loader__spinner" />

            <p className="loader__message">{message}</p>

            <p className="loader__hint">Esto puede tardar unos segundos</p>
        </div>
    );
}
