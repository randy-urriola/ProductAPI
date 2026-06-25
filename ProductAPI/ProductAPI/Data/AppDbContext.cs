using Microsoft.EntityFrameworkCore;
using ProductAPI.Features.Products.Models;
using ProductAPI.Features.Users.Models;
using System.Security.Cryptography;
using System.Text;

namespace ProductAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Tablas
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }

        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var adminId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var testerId = Guid.Parse("22222222-2222-2222-2222-222222222222");

            base.OnModelCreating(modelBuilder);

            // Configuración de Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired();
                entity.Property(p => p.Price).HasPrecision(18, 2).IsRequired();
                entity.Property(p => p.State).IsRequired();
                entity.Property(p => p.CreationDate).HasColumnType("datetimeoffset(3)");

                // Relación con UsuarioCreacion
                entity.HasOne(p => p.CreatedByUser)
                      .WithMany(u => u.CreatedProducts) // un usuario puede crear muchos productos
                      .HasForeignKey(p => p.CreatedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Relación con UsuarioModificacion
                entity.HasOne(p => p.ModifiedByUser)
                      .WithMany(u => u.ModifiedProducts) // un usuario puede modificar muchos productos
                      .HasForeignKey(p => p.ModifiedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración de User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.UserName).IsRequired();
                entity.Property(u => u.Email).IsRequired();
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.CreatedDate).HasColumnType("datetimeoffset(3)");
            });

            // Seed Data para usuarios
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = adminId,
                    UserName = "admin",
                    Email = "admin@productapi.com",
                    PasswordHash = HashPassword("admin123"), 
                    CreatedDate = DateTimeOffset.Now
                },
                new User
                {
                    Id = testerId,
                    UserName = "tester",
                    Email = "tester@productapi.com",
                    PasswordHash = HashPassword("test123"), 
                    CreatedDate = DateTimeOffset.Now
                }
            );

            // Seed Data para productos
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "Laptop Dell XPS",
                    Description = "Ultrabook de alto rendimiento",
                    Price = 1200.50m,
                    State = true,
                    CreatedByUserId = adminId,
                    CreationDate = DateTimeOffset.Now
                },
                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "Mouse Logitech",
                    Description = "Mouse inalámbrico ergonómico",
                    Price = 35.99m,
                    State = true,
                    CreatedByUserId = testerId,
                    CreationDate = DateTimeOffset.Now
                }
            );
        }
    }
}
