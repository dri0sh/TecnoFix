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
                                item.Quantity.ToString(CultureInfo.GetCultureInfo("es-CL")))));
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
                                item.Quantity.ToString())));
                }
            });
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
