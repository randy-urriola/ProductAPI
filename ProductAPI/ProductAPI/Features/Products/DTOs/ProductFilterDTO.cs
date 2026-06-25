namespace ProductAPI.Features.Products.DTOs
{
    public class ProductFilterDTO
    {
        public string? Search { get; set; }        // texto de búsqueda (nombre o descripción)
        public bool? State { get; set; }          // true = Disponible, false = Agotado
        public decimal? MinPrice { get; set; }    // precio mínimo
        public decimal? MaxPrice { get; set; }    // precio máximo
        public string? SortBy { get; set; }        // campo por el que ordenar (ej. Name, Price)
        public string? SortOrder { get; set; }     // asc o desc
        public int Page { get; set; } = 1;         // número de página
        public int PageSize { get; set; } = 10;    // tamaño de página
    }
}
