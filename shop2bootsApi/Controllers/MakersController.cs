using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shop2bootsApi.Models;

namespace shop2bootsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MakersController : ControllerBase
    {
        private readonly BootsCompanyContext _context;

        public MakersController(BootsCompanyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Maker>>> GetMakers()
        {
            var makers = await _context.Makers
                .Select(m => new
                {
                    m.Id,
                    m.Maker1
                })
                .ToListAsync();

            return Ok(makers);
        }
    }
}