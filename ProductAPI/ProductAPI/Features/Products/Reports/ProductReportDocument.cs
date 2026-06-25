using ProductAPI.Features.Products.DTOs;
using ProductAPI.Features.Products.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace ProductAPI.Features.Products.Reports
{
    public class ProductReportDocument : IDocument
    {
        private readonly List<Product> _products;
        private readonly ProductFilterDTO _filters;

        public ProductReportDocument(List<Product> products, ProductFilterDTO filters)
        {
            _products = products;
            _filters = filters;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(12));
                page.Header().AlignCenter().Text("📄 Reporte de Productos").FontSize(20).Bold().FontColor(Colors.Blue.Darken2);

                page.Content().Column(col =>
                {
                    // Mostrar filtros aplicados en un recuadro
                    col.Item().Background(Colors.Grey.Lighten3).Padding(5).Column(c =>
                    {
                        c.Item().Text("Filtros aplicados:").Bold().FontSize(13);

                        c.Item().Text($"- Buscar: {_filters.Search ?? "N/A"}");
                        c.Item().Text($"- Estado: {(_filters.State.HasValue ? (_filters.State.Value ? "Disponible" : "Agotado") : "Todos")}");
                        c.Item().Text($"- Precio: {(_filters.MinPrice.HasValue ? _filters.MinPrice.Value.ToString("C") : "0")} - {(_filters.MaxPrice.HasValue ? _filters.MaxPrice.Value.ToString("C") : "∞")}");
                        c.Item().Text($"- Orden: {_filters.SortBy} {_filters.SortOrder}");
                    });

                    // Tabla de productos
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(150); // Name
                            columns.RelativeColumn();    // Description
                            columns.ConstantColumn(80);  // Price
                            columns.ConstantColumn(60);  // State
                        });

                        // Encabezados
                        table.Header(header =>
                        {
                            header.Cell().Text("Nombre").Bold();
                            header.Cell().Text("Descripcion").Bold();
                            header.Cell().Text("Precio").Bold();
                            header.Cell().Text("Estado").Bold();
                        });

                        // Filas
                        int rowIndex = 0;
                        foreach (var p in _products)
                        {
                            var bgColor = rowIndex % 2 == 0 ? Colors.White : Colors.Grey.Lighten4;

                            table.Cell().Background(bgColor).Text(p.Name);
                            table.Cell().Background(bgColor).Text(p.Description ?? "-");
                            table.Cell().Background(bgColor).Text(p.Price.ToString("C", new CultureInfo("en-US")));
                            table.Cell().Background(bgColor).Text(p.State ? "Disponible" : "Agotado");

                            rowIndex++;
                        }
                    });
                });
                page.Footer()
                        .AlignRight()
                        .Text($"Generado el {DateTimeOffset.Now:dd/MM/yyyy HH:mm}");
            });
        }
    }
}
