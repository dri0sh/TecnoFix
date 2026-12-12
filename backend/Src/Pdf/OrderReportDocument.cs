using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using TecnoFix.Src.DTO.Order;

namespace TecnoFix.Src.Pdf;

/// <summary>
/// Reporte de la orden que se envía al cliente al pasar a Lista para retiro (ORD-004).
/// Usa los mismos datos del seguimiento (ORD-005).
/// </summary>
/// <param name="order">Datos del seguimiento de la orden.</param>
/// <param name="clientName">Nombre del cliente.</param>
public class OrderReportDocument(OrderTrackingDto order, string clientName) : TecnoFixDocument
{
    private readonly OrderTrackingDto _order = order;
    private readonly string _clientName = clientName;

    protected override string Title => $"Orden N.º {_order.OrderNumber}";

    protected override void ComposeContent(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(18);
            column.Item().Element(ComposeSummary);
            column.Item().Element(ComposeEquipment);

            if (_order.Budget != null)
            {
                column.Item().Element(ComposeBudget);
            }

            column.Item().Element(ComposeLogs);
        });
    }

    private void ComposeSummary(IContainer container)
    {
        container.Background(PdfTheme.SoftBackground).Padding(12).Row(row =>
        {
            row.RelativeItem().Column(column =>
            {
                column.Item().Text("Cliente").FontSize(9).FontColor(PdfTheme.MutedText);
                column.Item().Text(_clientName).Bold();
            });

            row.RelativeItem().Column(column =>
            {
                column.Item().Text("Estado actual").FontSize(9).FontColor(PdfTheme.MutedText);
                column.Item().Text(_order.Status).Bold().FontColor(PdfTheme.Primary);
            });
        });
    }

    private void ComposeEquipment(IContainer container)
    {
        var serialNumber = string.IsNullOrWhiteSpace(_order.SerialNumber)
            ? "No informado"
            : _order.SerialNumber;

        container.Column(column =>
        {
            column.Spacing(6);
            column.Item().Element(item => SectionTitle(item, "Detalles del equipo"));
            column.Item().Element(item => Field(item, "Tipo de equipo", _order.EquipmentType));
            column.Item().Element(item => Field(item, "Marca y modelo", _order.BrandModel));
            column.Item().Element(item => Field(item, "Número de serie", serialNumber));
            column.Item().Element(item => Field(item, "Falla reportada", _order.ReportedFault));
        });
    }

    private void ComposeBudget(IContainer container)
    {
        var budget = _order.Budget!;

        container.Column(column =>
        {
            column.Spacing(6);
            column.Item().Element(item => SectionTitle(item, "Presupuesto"));
            column.Item().Element(item => Field(item, "Diagnóstico técnico", budget.TechnicalDiagnosis ?? "Sin diagnóstico"));
            column.Item().Element(item => Field(item, "Mano de obra", PdfFormat.Money(budget.LaborCost)));
            column.Item().Element(item => Field(item, "Repuestos", PdfFormat.Money(budget.PartsCost)));

            // El total va destacado con el gris elegido por el cliente
            column.Item().Background(PdfTheme.TotalBackground).Padding(8).Row(row =>
            {
                row.ConstantItem(130).Text("Total").Bold();
                row.RelativeItem().Text(PdfFormat.Money(budget.TotalCost)).Bold();
            });
        });
    }

    private void ComposeLogs(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(6);
            column.Item().Element(item => SectionTitle(item, "Bitácora"));

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(85);
                    columns.ConstantColumn(85);
                    columns.RelativeColumn(1.2f);
                    columns.RelativeColumn(2);
                });

                table.Header(header =>
                {
                    header.Cell().Element(cell => HeaderCell(cell, "Fecha y hora"));
                    header.Cell().Element(cell => HeaderCell(cell, "Estado"));
                    header.Cell().Element(cell => HeaderCell(cell, "Responsable"));
                    header.Cell().Element(cell => HeaderCell(cell, "Comentario"));
                });

                foreach (var log in _order.Logs)
                {
                    // En la base de datos el rol se guarda sin tilde
                    var role = log.ResponsibleRole == "Tecnico" ? "Técnico" : log.ResponsibleRole;

                    var responsible = string.IsNullOrEmpty(role)
                        ? log.ResponsibleName
                        : $"{log.ResponsibleName} ({role})";

                    table.Cell().Element(cell => BodyCell(cell, PdfFormat.Date(log.CreatedAt)));
                    table.Cell().Element(cell => BodyCell(cell, log.Status));
                    table.Cell().Element(cell => BodyCell(cell, responsible));
                    table.Cell().Element(cell => BodyCell(cell, log.Comment));
                }
            });
        });
    }
}
