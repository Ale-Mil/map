using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shop2bootsApi.Models;
using System.Text.Json;

namespace shop2bootsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly BootsCompanyContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductsController(BootsCompanyContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetProducts(
            string? searchTerm = null,
            bool isSortDescending = false,
            int? supplierId = null)
        {
            var query = _context.Products
                .Include(p => p.ProductNameFkNavigation)
                .Include(p => p.SupplierFkNavigation)
                .Include(p => p.MakerFkNavigation)
                .Include(p => p.CategoryGoodFkNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var terms = searchTerm.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                foreach (var term in terms)
                {
                    string lowerTerm = term.ToLower();
                    query = query.Where(p =>
                        (p.Articul != null && p.Articul.ToLower().Contains(lowerTerm)) ||
                        (p.ProductNameFkNavigation != null && p.ProductNameFkNavigation.ProductName != null &&
                         p.ProductNameFkNavigation.ProductName.ToLower().Contains(lowerTerm)) ||
                        (p.Description != null && p.Description.ToLower().Contains(lowerTerm)) ||
                        (p.SupplierFkNavigation != null && p.SupplierFkNavigation.Supplier1 != null &&
                         p.SupplierFkNavigation.Supplier1.ToLower().Contains(lowerTerm)) ||
                        (p.MakerFkNavigation != null && p.MakerFkNavigation.Maker1 != null &&
                         p.MakerFkNavigation.Maker1.ToLower().Contains(lowerTerm)) ||
                        (p.CategoryGoodFkNavigation != null && p.CategoryGoodFkNavigation.Category != null &&
                         p.CategoryGoodFkNavigation.Category.ToLower().Contains(lowerTerm))
                    );
                }
            }

            if (supplierId.HasValue && supplierId != 0)
                query = query.Where(p => p.SupplierFk == supplierId.Value);

            query = isSortDescending
                ? query.OrderByDescending(p => p.Price)
                : query.OrderBy(p => p.Price);

            var products = await query
                .Select(p => new
                {
                    p.Id,
                    p.Articul,
                    p.ProductNameFk,
                    p.Measurement,
                    p.Price,
                    p.SupplierFk,
                    p.MakerFk,
                    p.CategoryGoodFk,
                    p.CurrentDiscount,
                    p.QuantityInStock,
                    p.Description,
                    p.Photo,
                    ProductName = p.ProductNameFkNavigation != null ? p.ProductNameFkNavigation.ProductName : null,
                    Maker = p.MakerFkNavigation != null ? p.MakerFkNavigation.Maker1 : null,
                    Supplier = p.SupplierFkNavigation != null ? p.SupplierFkNavigation.Supplier1 : null,
                    Category = p.CategoryGoodFkNavigation != null ? p.CategoryGoodFkNavigation.Category : null
                })
                .ToListAsync();

            return Ok(products);
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetProduct(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductNameFkNavigation)
                .Include(p => p.SupplierFkNavigation)
                .Include(p => p.MakerFkNavigation)
                .Include(p => p.CategoryGoodFkNavigation)
                .Where(p => p.Id == id)
                .Select(p => new
                {
                    p.Id,
                    p.Articul,
                    p.ProductNameFk,
                    p.Measurement,
                    p.Price,
                    p.SupplierFk,
                    p.MakerFk,
                    p.CategoryGoodFk,
                    p.CurrentDiscount,
                    p.QuantityInStock,
                    p.Description,
                    p.Photo,
                    ProductName = p.ProductNameFkNavigation != null ? p.ProductNameFkNavigation.ProductName : null,
                    Maker = p.MakerFkNavigation != null ? p.MakerFkNavigation.Maker1 : null,
                    Supplier = p.SupplierFkNavigation != null ? p.SupplierFkNavigation.Supplier1 : null,
                    Category = p.CategoryGoodFkNavigation != null ? p.CategoryGoodFkNavigation.Category : null
                })
                .FirstOrDefaultAsync();

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        
        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(
            [FromForm] string productData,
            IFormFile? imageFile)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var product = JsonSerializer.Deserialize<Product>(productData, options);
                if (product == null)
                    return BadRequest("Invalid product data");

                
                if (product.Price <= 0)
                    return BadRequest("Цена должна быть больше нуля");
                if (product.QuantityInStock < 0)
                    return BadRequest("Количество не может быть отрицательным");

               
                product.Id = 0;
                product.Price = Math.Round(product.Price, 2);

                
                if (imageFile != null && imageFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_environment.WebRootPath ?? "wwwroot", "images");

                   
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    
                    string uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(imageFile.FileName)}";
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                   
                    product.Photo = uniqueFileName;
                }

                
                product.CategoryGoodFkNavigation = null;
                product.MakerFkNavigation = null;
                product.ProductNameFkNavigation = null;
                product.SupplierFkNavigation = null;

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

      
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id,
            [FromForm] string productData,
            IFormFile? imageFile)
        {
            try
            {
                var existingProduct = await _context.Products.FindAsync(id);
                if (existingProduct == null)
                    return NotFound();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var updatedProduct = JsonSerializer.Deserialize<Product>(productData, options);
                if (updatedProduct == null)
                    return BadRequest("Invalid product data");

                
                existingProduct.Articul = updatedProduct.Articul;
                existingProduct.ProductNameFk = updatedProduct.ProductNameFk;
                existingProduct.Measurement = updatedProduct.Measurement;
                existingProduct.Price = updatedProduct.Price;
                existingProduct.SupplierFk = updatedProduct.SupplierFk;
                existingProduct.MakerFk = updatedProduct.MakerFk;
                existingProduct.CategoryGoodFk = updatedProduct.CategoryGoodFk;
                existingProduct.CurrentDiscount = updatedProduct.CurrentDiscount;
                existingProduct.QuantityInStock = updatedProduct.QuantityInStock;
                existingProduct.Description = updatedProduct.Description;

                // Замена изображения
                if (imageFile != null && imageFile.Length > 0)
                {
                    // Удаляем старое изображение
                    if (!string.IsNullOrEmpty(existingProduct.Photo))
                    {
                        string oldPath = Path.Combine(_environment.WebRootPath ?? "wwwroot", "images", existingProduct.Photo);
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }

                    // Сохраняем новое
                    string uploadsFolder = Path.Combine(_environment.WebRootPath ?? "wwwroot", "images");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(imageFile.FileName)}";
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    existingProduct.Photo = uniqueFileName;
                }

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}/check-orders")]
        public async Task<ActionResult> CheckProductInOrders(int id)
        {
            var product = await _context.Products
                .Include(p => p.ComposionOrders)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound(new { message = "Товар не найден" });

            var result = new
            {
                ProductId = product.Id,
                ProductName = product.Articul,
                IsInOrders = product.ComposionOrders.Any(),
                OrdersCount = product.ComposionOrders.Count,
                Orders = product.ComposionOrders.Select(co => new
                {
                    OrderId = co.OrderFk,
                    Quantity = co.Quantity,
                    Articul = co.Articul
                }).ToList()
            };

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var product = await _context.Products
                    .Include(p => p.ComposionOrders)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (product == null)
                    return NotFound(new { message = "Товар не найден" });

                if (product.ComposionOrders != null && product.ComposionOrders.Any())
                {
                    return BadRequest(new
                    {
                        message = "Невозможно удалить товар, так как он присутствует в заказах",
                        ordersCount = product.ComposionOrders.Count
                    });
                }

                // Удаляем изображение
                if (!string.IsNullOrEmpty(product.Photo))
                {
                    string imagePath = Path.Combine(_environment.WebRootPath ?? "wwwroot", "images", product.Photo);
                    if (System.IO.File.Exists(imagePath))
                        System.IO.File.Delete(imagePath);
                }

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Товар успешно удален" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Внутренняя ошибка сервера: {ex.Message}" });
            }
        }
    }
}