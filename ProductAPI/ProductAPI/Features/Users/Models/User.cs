using ProductAPI.Features.Products.Models;

namespace ProductAPI.Features.Users.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTimeOffset CreatedDate { get; set; }

        // Relaciones inversas
        public ICollection<Product> CreatedProducts { get; set; } = new List<Product>();
        public ICollection<Product> ModifiedProducts { get; set; } = new List<Product>();
    }
}
