using TecnoFix.Src.Services.Interfaces;

namespace TecnoFix.Src.Services;

/// <summary>
/// Implementa el servicio de envío de correos electrónicos utilizando la API de Brevo.
/// </summary>
/// <param name="httpClient">
/// Cliente HTTP para llamar a la API de Brevo.
/// </param>
/// <param name="configuration">
/// Configuración de la aplicación.
/// </param>
public class BrevoEmailSender(HttpClient httpClient, IConfiguration configuration) : IEmailSender
{
    // Dirección de la API de Brevo para enviar correos
    private const string API_URL = "https://api.brevo.com/v3/smtp/email";

    private readonly HttpClient _httpClient = httpClient;
    private readonly IConfiguration _configuration = configuration;

    /// <summary>
    /// Envía un correo electrónico utilizando Brevo.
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
    /// Archivo adjunto opcional.
    /// </param>
    /// <returns>
    /// Una tarea que representa la operación de envío del correo.
    /// </returns>
    public async Task SendEmailAsync(
        string recipient,
        string subject,
        string htmlBody,
        EmailAttachment? attachment = null)
    {
        var apiKey = _configuration["Brevo:ApiKey"] ?? throw new InvalidOperationException("Falta configurar Brevo:ApiKey");

        var fromEmail = _configuration["Brevo:FromEmail"] ?? throw new InvalidOperationException("Falta configurar Brevo:FromEmail");

        var fromName = _configuration["Brevo:FromName"] ?? "TecnoFix";

        var body = new Dictionary<string, object>
        {
            ["sender"] = new { name = fromName, email = fromEmail },
            ["to"] = new[] { new { email = recipient } },
            ["subject"] = subject,
            ["htmlContent"] = htmlBody
        };

        // Adjunto opcional (ORD-004 envía el reporte de la orden en PDF)
        if (attachment != null)
        {
            body["attachment"] = new[]
            {
                new { name = attachment.FileName, content = Convert.ToBase64String(attachment.Content) }
            };
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, API_URL)
        {
            Content = JsonContent.Create(body)
        };

        request.Headers.Add("api-key", apiKey);

        var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();

            throw new InvalidOperationException($"Brevo devolvió {(int)response.StatusCode}: {errorBody}");
        }
    }
}
