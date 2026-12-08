using System.Globalization;

namespace TecnoFix.Src.Pdf;

/// <summary>
/// Colores de la paleta aprobada por el cliente, para todos los PDF.
/// </summary>
public static class PdfTheme
{
    public const string Primary = "#3A35E0";
    public const string PrimarySoft = "#ECEBFF";
    public const string Text = "#111111";
    public const string MutedText = "#6B6B78";
    public const string SoftBorder = "#E3E3E8";
    public const string SoftBackground = "#F7F7FC";

    // Gris del total del presupuesto, elegido por el cliente
    public const string TotalBackground = "#E3E3E3";

    public const float BaseFontSize = 10;
}

/// <summary>
/// Formatos de fecha y dinero para los PDF.
/// </summary>
public static class PdfFormat
{
    private static readonly CultureInfo ChileCulture = new("es-CL");

    private static readonly TimeZoneInfo ChileTimeZone = GetChileTimeZone();

    private static TimeZoneInfo GetChileTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("America/Santiago");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Pacific SA Standard Time");
        }
    }

    // Las fechas se guardan en UTC y se muestran en hora de Chile
    public static string Date(DateTime utcDate)
    {
        var chileDate = TimeZoneInfo.ConvertTimeFromUtc(
            DateTime.SpecifyKind(utcDate, DateTimeKind.Utc),
            ChileTimeZone);

        return chileDate.ToString("dd-MM-yyyy HH:mm", ChileCulture);
    }

    public static string Money(decimal amount) => "$" + amount.ToString("N0", ChileCulture);
}
