using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace TecnoFix.Src.Pdf;

/// <summary>
/// Base común de los PDF de TecnoFix: página, encabezado con el logo y pie.
/// Cada documento solo define su título y su contenido.
/// </summary>
public abstract class TecnoFixDocument : IDocument
{
    // Logo aprobado por el cliente
    private static readonly string LogoPath = Path.Combine(AppContext.BaseDirectory, "Assets", "logo.png");

    protected abstract string Title { get; }

    protected abstract void ComposeContent(IContainer container);

    public byte[] ToPdf() => this.GeneratePdf();

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.Letter);
            page.Margin(40);
            page.DefaultTextStyle(style => style.FontSize(PdfTheme.BaseFontSize).FontColor(PdfTheme.Text));

            page.Header().Element(ComposeHeader);
            page.Content().PaddingVertical(16).Element(ComposeContent);
            page.Footer().Element(ComposeFooter);
        });
    }

    private void ComposeHeader(IContainer container)
    {
        container.BorderBottom(1).BorderColor(PdfTheme.SoftBorder).PaddingBottom(10).Row(row =>
        {
            row.RelativeItem().Column(column =>
            {
                column.Item().Text(Title).FontSize(16).Bold();
                column.Item()
                    .Text($"Generado el {PdfFormat.Date(DateTime.UtcNow)}")
                    .FontSize(9).FontColor(PdfTheme.MutedText);
            });

            row.ConstantItem(150).AlignRight().AlignMiddle().Height(34).Image(LogoPath).FitHeight();
        });
    }

    private static void ComposeFooter(IContainer container)
    {
        container.AlignCenter().Text(text =>
        {
            text.DefaultTextStyle(style => style.FontSize(9).FontColor(PdfTheme.MutedText));
            text.Span("Página ");
            text.CurrentPageNumber();
            text.Span(" de ");
            text.TotalPages();
        });
    }

    // Ayudas que puede usar cualquier documento

    protected static void SectionTitle(IContainer container, string title)
    {
        container.PaddingBottom(2).Text(title).FontSize(13).Bold();
    }

    protected static void Field(IContainer container, string label, string value)
    {
        container.Row(row =>
        {
            row.ConstantItem(130).Text(label).FontColor(PdfTheme.MutedText);
            row.RelativeItem().Text(value);
        });
    }

    protected static void HeaderCell(IContainer container, string value)
    {
        container.Background(PdfTheme.PrimarySoft).Padding(6)
            .Text(value).Bold().FontColor(PdfTheme.Primary);
    }

    protected static void BodyCell(IContainer container, string value)
    {
        container.BorderBottom(1).BorderColor(PdfTheme.SoftBorder).Padding(6).Text(value);
    }
}
