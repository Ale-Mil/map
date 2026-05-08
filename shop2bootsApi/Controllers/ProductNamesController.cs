using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shop2bootsApi.Models;

namespace shop2bootsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductNamesController : ControllerBase
    {
        private readonly BootsCompanyContext _context;

        public ProductNamesController(BootsCompanyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductsName>>> GetProductNames()
        {
            var productNames = await _context.ProductsNames
                .Select(pn => new
                {
                    pn.Id,
                    pn.ProductName
                })
                .ToListAsync();

            return Ok(productNames);
        }
    }
}