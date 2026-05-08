using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shop2bootsApi.Models;

namespace shop2bootsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly BootsCompanyContext _context;

        public CategoriesController(BootsCompanyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryGood>>> GetCategories()
        {
            var categories = await _context.CategoryGoods
                .Select(c => new
                {
                    c.Id,
                    c.Category
                })
                .ToListAsync();

            return Ok(categories);
        }
    }
}