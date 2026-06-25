using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ProductAPI.Data;
using ProductAPI.Features.Products.DTOs;
using ProductAPI.Features.Products.Models;
using ProductAPI.Features.Products.Services;
using QuestPDF.Helpers;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ProductAPI.Features.Products.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;

        public ProductsController(ProductService productService)
        {
            _productService = productService;
        }

        // Endpoint para obtener productos con filtros
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ProductFilterDTO filters)
        {
            var (items, totalCount) = await _productService.GetProductsAsync(filters);
            var totalPages = (int)Math.Ceiling((double)totalCount / filters.PageSize);

            return Ok(new
            {
                data = items,
                totalCount,
                totalPages,
                currentPage = filters.Page
            });
        }

        // Endpoint para obtener un producto por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        // Endpoint para crear un producto
        [HttpPost]
        public async Task<IActionResult> Create(ProductCreateDTO dto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var product = await _productService.CreateAsync(dto, userId);
            return Ok(product);
        }

        // Endpoint para actualizar un producto
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, ProductUpdateDTO dto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var updated = await _productService.UpdateAsync(id, dto, userId);
            if (!updated) return NotFound();
            return NoContent();
        }

        // Endpoint para eliminar un producto
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _productService.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        // Endpoint para reporte PDF
        [HttpGet("report")]
        public async Task<IActionResult> GetReport([FromQuery] ProductFilterDTO filters)
        {
            var pdfBytes = await _productService.GenerateReportAsync(filters);
            return File(pdfBytes, "application/pdf", "ReporteProductos.pdf");
        }
    }
}
