using Microsoft.EntityFrameworkCore;
using ProductAPI.Data;
using ProductAPI.Features.Products.DTOs;
using ProductAPI.Features.Products.Models;
using ProductAPI.Features.Products.Reports;
using QuestPDF.Fluent;

namespace ProductAPI.Features.Products.Services
{
    public class ProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        // Obtener todos los productos con filtros y paginación
        public async Task<(List<Product> Items, int TotalCount)> GetProductsAsync(ProductFilterDTO filters)
        {
            var query = _context.Products.AsQueryable();

            // Filtros dinámicos
            if (!string.IsNullOrEmpty(filters.Search))
                query = query.Where(p => p.Name.Contains(filters.Search) ||
                                         p.Description.Contains(filters.Search));

            if (filters.State.HasValue)
                query = query.Where(p => p.State == filters.State.Value);

            if (filters.MinPrice.HasValue)
                query = query.Where(p => p.Price >= filters.MinPrice.Value);

            if (filters.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= filters.MaxPrice.Value);

            var totalCount = await query.CountAsync(); // Para poner por ejemplo página 1 de 5

            // Ordenamiento dinámico
            if (!string.IsNullOrEmpty(filters.SortBy))
            {
                query = filters.SortOrder?.ToLower() == "asc"
                    ? query.OrderBy(p => EF.Property<object>(p, filters.SortBy))
                    : query.OrderByDescending(p => EF.Property<object>(p, filters.SortBy));
            }

            // Paginación
            var items = await query
            .Skip((filters.Page - 1) * filters.PageSize)
            .Take(filters.PageSize)
            .ToListAsync();

            return (items, totalCount);
        }

        // Obtener por Id
        public async Task<ProductDTO?> GetByIdAsync(Guid id)
        {
            var p = await _context.Products.FindAsync(id);
            if (p == null) return null;

            return new ProductDTO
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                State = p.State
            };
        }

        // Crear
        public async Task<ProductDTO> CreateAsync(ProductCreateDTO dto, Guid userId)
        {
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                State = dto.State,
                CreatedByUserId = userId,
                CreationDate = DateTimeOffset.Now
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return new ProductDTO
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                State = product.State
            };
        }

        // Actualizar
        public async Task<bool> UpdateAsync(Guid id, ProductUpdateDTO dto, Guid userId)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.State = dto.State;
            product.ModifiedByUserId = userId;
            product.ModificationDate = DateTimeOffset.Now;

            await _context.SaveChangesAsync();
            return true;
        }

        // Eliminar
        public async Task<bool> DeleteAsync(Guid id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        // Generar reporte PDF con QuestPDF

        public async Task<List<ProductDTO>> GetAllAsync()
        {
            return await _context.Products
                .Select(p => new ProductDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    State = p.State
                })
                .ToListAsync();
        }

        public async Task<byte[]> GenerateReportAsync(ProductFilterDTO filters)
        {
            var (items, _) = await GetProductsAsync(filters);
            var document = new ProductReportDocument(items, filters);

            using var stream = new MemoryStream();
            document.GeneratePdf(stream);
            return stream.ToArray();
        }
    }
}