using ProductAPI.Features.Users.Models;
using System.ComponentModel.DataAnnotations;

namespace ProductAPI.Features.Products.Models
{
    public class Product
    {
        public Guid Id { get; set; }                // Llave primaria
        [Required]
        public string Name { get; set; } = "";    // Requerido
        public string? Description { get; set; }    // Opcional
        [Required]
        public decimal Price { get; set; }         // Requerido
        [Required]
        public bool State { get; set; }            // Requerido
        
        public Guid CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; } = null!;
        public Guid? ModifiedByUserId { get; set; }
        public User? ModifiedByUser { get; set; }
        public DateTimeOffset CreationDate { get; set; }
        public DateTimeOffset? ModificationDate { get; set; }
    }
}
