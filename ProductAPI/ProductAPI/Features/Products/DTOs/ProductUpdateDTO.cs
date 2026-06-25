namespace ProductAPI.Features.Products.DTOs
{
    public class ProductUpdateDTO
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool State { get; set; }
    }
}
