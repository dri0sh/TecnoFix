
using QuestPDF.Fluent;
using TecnoFix.Src.DTO.Statistics;
using TecnoFix.Src.Services.Interfaces;

namespace TecnoFix.Src.Services;

/// <summary>
/// Genera informes PDF con estadísticas de órdenes de reparación (ADM-002).
/// </summary>
public class OrderStatisticsPdfService : IOrderStatisticsPdfService
{
    private const string PRIMARY_COLOR = "#3A35E0";
    private const string PRIMARY_SOFT_COLOR = "#ECEBFF";
    private const string TEXT_COLOR = "#111111";
    private const string SECONDARY_TEXT_COLOR = "#6B6B78";
    private const string BORDER_SOFT_COLOR = "#E3E3E8";
    private const string BACKGROUND_SOFT_COLOR = "#F7F7FC";
    private const string WHITE_COLOR = "#FFFFFF";

    /// <inheritdoc />
    public byte[] GenerateOrderStatisticsPdf(
        OrderStatisticsDto statistics,
        DateOnly startDate,
        DateOnly endDate)
    {
        ArgumentNullException.ThrowIfNull(statistics);

        if (startDate > endDate)
        {
            throw new ArgumentException(
                "La fecha de inicio no puede ser posterior a la fecha de término.");
        }

        return Document.Create(document => document.Page(page =>
        {
            page.Margin(40);

            page.Header().Background(PRIMARY_SOFT_COLOR)
                .Padding(16)
                .Column(header =>
                {
                    header.Item()
                        .Text("TecnoFix")
                        .FontSize(10)
                        .FontColor(SECONDARY_TEXT_COLOR);

                    header.Item()
                        .PaddingTop(6)
                        .Text("Estadísticas de órdenes")
                        .FontSize(20)
                        .Bold()
                        .FontColor(PRIMARY_COLOR);

                    header.Item()
                        .PaddingTop(8)
                        .Text($"Período: {startDate:dd/MM/yyyy} al {endDate:dd/MM/yyyy}")
                        .FontSize(10)
                        .FontColor(TEXT_COLOR);
                });

            page.Content().PaddingTop(24).Column(column =>
            {
                column.Spacing(24);

                // Estadísticas de órdenes por estado.
                column.Item().Column(section =>
                {
                    section.Spacing(10);

                    section.Item()
                        .Text("Órdenes por estado")
                        .FontSize(14)
                        .Bold()
                        .FontColor(TEXT_COLOR);

                    if (statistics.OrdersByStatus.Count == 0)
                    {
                        section.Item()
                            .Background(BACKGROUND_SOFT_COLOR)
                            .Padding(10)
                            .Text("No hay órdenes para el período consultado.")
                            .FontSize(10)
                            .FontColor(SECONDARY_TEXT_COLOR);
                    }
                    else
                    {
                        section.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(1);
                            });

                            table.Header(header =>
                            {
                                header.Cell()
                                    .Background(PRIMARY_COLOR)
                                    .Padding(8)
                                    .Text("Estado")
                                    .FontColor(WHITE_COLOR)
                                    .Bold();

                                header.Cell()
                                    .Background(PRIMARY_COLOR)
                                    .Padding(8)
                                    .AlignRight()
                                    .Text("Cantidad")
                                    .FontColor(WHITE_COLOR)
                                    .Bold();
                            });

                            foreach (var item in statistics.OrdersByStatus)
                            {
                                table.Cell()
                                    .BorderBottom(1)
                                    .BorderColor(BORDER_SOFT_COLOR)
                                    .Padding(8)
                                    .Text(item.Status)
                                    .FontColor(TEXT_COLOR);

                                table.Cell()
                                    .BorderBottom(1)
                                    .BorderColor(BORDER_SOFT_COLOR)
                                    .Padding(8)
                                    .AlignRight()
                                    .Text(item.Quantity.ToString())
                                    .FontColor(TEXT_COLOR);
                            }
                        });
                    }
                });

                // Estadísticas de órdenes por técnico responsable.
                column.Item().Column(section =>
                {
                    section.Spacing(10);

                    section.Item()
                        .Text("Órdenes por técnico responsable")
                        .FontSize(14)
                        .Bold()
                        .FontColor(TEXT_COLOR);

                    if (statistics.OrdersByTechnician.Count == 0)
                    {
                        section.Item()
                            .Background(BACKGROUND_SOFT_COLOR)
                            .Padding(10)
                            .Text("No hay órdenes para el período consultado.")
                            .FontSize(10)
                            .FontColor(SECONDARY_TEXT_COLOR);
                    }
                    else
                    {
                        section.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(1);
                            });

                            table.Header(header =>
                            {
                                header.Cell()
                                    .Background(PRIMARY_COLOR)
                                    .Padding(8)
                                    .Text("Técnico responsable")
                                    .FontColor(WHITE_COLOR)
                                    .Bold();

                                header.Cell()
                                    .Background(PRIMARY_COLOR)
                                    .Padding(8)
                                    .AlignRight()
                                    .Text("Cantidad")
                                    .FontColor(WHITE_COLOR)
                                    .Bold();
                            });

                            foreach (var item in statistics.OrdersByTechnician)
                            {
                                table.Cell()
                                    .BorderBottom(1)
                                    .BorderColor(BORDER_SOFT_COLOR)
                                    .Padding(8)
                                    .Text(item.TechnicianName)
                                    .FontColor(TEXT_COLOR);

                                table.Cell()
                                    .BorderBottom(1)
                                    .BorderColor(BORDER_SOFT_COLOR)
                                    .Padding(8)
                                    .AlignRight()
                                    .Text(item.Quantity.ToString())
                                    .FontColor(TEXT_COLOR);
                            }
                        });
                    }
                });
            });
        })).GeneratePdf();
    }
}
