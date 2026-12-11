using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using TecnoFix.Src.DTO.Statistics;
using System.Globalization;

namespace TecnoFix.Src.Pdf;

/// <summary>
/// Documento PDF con las estadísticas de órdenes de reparación (ADM-002).
/// Utiliza la estructura visual compartida de TecnoFix.
/// </summary>
/// <param name="statistics">Estadísticas de órdenes consultadas.</param>
/// <param name="startDate">Fecha inicial del período.</param>
/// <param name="endDate">Fecha final del período.</param>
public class OrderStatisticsDocument(
    OrderStatisticsDto statistics,
    DateOnly startDate,
    DateOnly endDate) : TecnoFixDocument
{
    private static readonly CultureInfo ChileCulture =
        CultureInfo.GetCultureInfo("es-CL");

    private readonly OrderStatisticsDto _statistics = statistics;
    private readonly DateOnly _startDate = startDate;
    private readonly DateOnly _endDate = endDate;

    protected override string Title => "Estadísticas de órdenes";

    protected override void ComposeContent(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(18);

            column.Item().Element(ComposePeriod);
            column.Item().Element(ComposeOrdersByStatus);
            column.Item().Element(ComposeOrdersByTechnician);
            column.Item().Element(ComposeBudgetDecisions);
            column.Item().Element(ComposeAverageAttentionTime);
            column.Item().ShowEntire().Element(ComposeTotalInvoiced);
        });
    }

    private void ComposePeriod(IContainer container)
    {
        container.Background(PdfTheme.SoftBackground).Padding(10).Element(
            item => Field(
                item,
                "Período consultado",
                $"{_startDate:dd/MM/yyyy} al {_endDate:dd/MM/yyyy}"));
    }

    private void ComposeOrdersByStatus(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(6);

            column.Item().Element(
                item => SectionTitle(item, "Órdenes por estado"));

            if (_statistics.OrdersByStatus.Count == 0)
            {
                column.Item().Element(ComposeEmptyMessage);
                return;
            }

            column.Item().ExtendHorizontal().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3);
                    columns.RelativeColumn(1);
                });

                table.Header(header =>
                {
                    header.Cell().Element(
                        cell => HeaderCell(cell, "Estado"));

                    header.Cell().Element(
                        cell => cell.AlignCenter().Element(
                            item => HeaderCell(item, "Cantidad")));
                });

                foreach (var item in _statistics.OrdersByStatus)
                {
                    table.Cell().Element(
                        cell => BodyCell(cell, item.Status));

                    table.Cell().Element(
                        cell => cell.AlignCenter().Element(
                            inner => BodyCell(
                                inner,
                                item.Quantity.ToString(ChileCulture))));
                }
            });
        });
    }

    private void ComposeOrdersByTechnician(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(6);

            column.Item().Element(
                item => SectionTitle(
                    item,
                    "Órdenes por técnico responsable"));

            if (_statistics.OrdersByTechnician.Count == 0)
            {
                column.Item().Element(ComposeEmptyMessage);
                return;
            }

            column.Item().ExtendHorizontal().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3);
                    columns.RelativeColumn(1);
                });

                table.Header(header =>
                {
                    header.Cell().Element(
                        cell => HeaderCell(
                            cell,
                            "Técnico responsable"));

                    header.Cell().Element(
                        cell => cell.AlignCenter().Element(
                            item => HeaderCell(item, "Cantidad")));
                });

                foreach (var item in _statistics.OrdersByTechnician)
                {
                    table.Cell().Element(
                        cell => BodyCell(
                            cell,
                            item.TechnicianName));

                    table.Cell().Element(
                        cell => cell.AlignCenter().Element(
                            inner => BodyCell(
                                inner,
                                item.Quantity.ToString(ChileCulture))));
                }
            });
        });
    }

    private void ComposeBudgetDecisions(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(6);

            column.Item().Element(
                item => SectionTitle(
                    item,
                    "Presupuestos aprobados y rechazados"));

            column.Item().ExtendHorizontal().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3);
                    columns.RelativeColumn(1);
                });

                table.Header(header =>
                {
                    header.Cell().Element(
                        cell => HeaderCell(cell, "Decisión"));

                    header.Cell().Element(
                        cell => cell.AlignCenter().Element(
                            item => HeaderCell(item, "Cantidad")));
                });

                table.Cell().Element(
                    cell => BodyCell(cell, "Aprobados"));

                table.Cell().Element(
                    cell => cell.AlignCenter().Element(
                        inner => BodyCell(
                            inner,
                            _statistics.ApprovedBudgets.ToString(ChileCulture))));

                table.Cell().Element(
                    cell => BodyCell(cell, "Rechazados"));

                table.Cell().Element(
                    cell => cell.AlignCenter().Element(
                        inner => BodyCell(
                            inner,
                            _statistics.RejectedBudgets.ToString(ChileCulture))));
            });
        });
    }

    private void ComposeAverageAttentionTime(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(6);

            column.Item().Element(
                item => SectionTitle(
                    item,
                    "Tiempo promedio de atención"));

            var value = _statistics.AverageAttentionTimeDays.HasValue
                ? $"{_statistics.AverageAttentionTimeDays.Value.ToString("N1", ChileCulture)} días corridos"
                : "No existen órdenes entregadas en el rango de fechas seleccionado";

            column.Item().Background(PdfTheme.SoftBackground).Padding(10).Text(
                text =>
                {
                    text.Span(value)
                        .FontSize(10)
                        .FontColor(PdfTheme.Text);
                });
        });
    }

    private void ComposeTotalInvoiced(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(6);

            column.Item().Element(
                item => SectionTitle(
                    item,
                    "Monto total facturado"));

            column.Item().Background(PdfTheme.SoftBackground).Padding(10).Element(
                item => Field(
                    item,
                    "Total facturado",
                    PdfFormat.Money(_statistics.TotalInvoiced)));
        });
    }

    private static void ComposeEmptyMessage(IContainer container)
    {
        container.Background(PdfTheme.SoftBackground)
            .Padding(10)
            .Text("No hay órdenes para el período consultado.")
            .FontSize(10)
            .FontColor(PdfTheme.MutedText);
    }
}
