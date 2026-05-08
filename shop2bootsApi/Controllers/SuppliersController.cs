using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shop2bootsApi.Models;

namespace shop2bootsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SuppliersController : ControllerBase
    {
        private readonly BootsCompanyContext _context;

        public SuppliersController(BootsCompanyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetSuppliers()
        {
            var suppliers = await _context.Suppliers
                .Select(s => new
                {
                    s.Id,
                    s.Supplier1
                })
                .ToListAsync();

            return Ok(suppliers);
        }
    }
}