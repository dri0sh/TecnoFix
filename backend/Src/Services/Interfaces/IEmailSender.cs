namespace TecnoFix.Src.Services.Interfaces;

/// <summary>
/// Define las operaciones relacionadas con el envío de correos electrónicos.
/// </summary>
public interface IEmailSender
{
    /// <summary>
    /// Envía un correo electrónico a la dirección de destino especificada
    /// con el asunto y el cuerpo HTML proporcionados.
    /// </summary>
    /// <param name="recipient">
    /// Dirección de correo electrónico del destinatario.
    /// </param>
    /// <param name="subject">
    /// Asunto del correo electrónico.
    /// </param>
    /// <param name="htmlBody">
    /// Cuerpo del correo electrónico en formato HTML.
    /// </param>
    /// <param name="attachment">
    /// Archivo adjunto opcional, por ejemplo un PDF.
    /// </param>
    /// <returns>
    /// Una tarea que representa la operación de envío del correo.
    /// </returns>
    Task SendEmailAsync(string recipient, string subject, string htmlBody, EmailAttachment? attachment = null);
}

/// <summary>
/// Archivo que se adjunta a un correo.
/// </summary>
/// <param name="FileName">Nombre del archivo, por ejemplo orden-12.pdf.</param>
/// <param name="Content">Contenido del archivo.</param>
/// <param name="ContentType">Tipo del archivo, por ejemplo application/pdf.</param>
public record EmailAttachment(string FileName, byte[] Content, string ContentType);