using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shop2bootsApi.Models;
using shop2bootsApi.Controllers;

namespace shop2bootsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly BootsCompanyContext _context;

        public UsersController(BootsCompanyContext context)
        {
            _context = context;
        }

        [HttpGet("login")]
        public async Task<ActionResult<User>> Login(string login, string password)
        {
            var user = await _context.Users
                .Include(u => u.RoleEmloyeesFkNavigation)
                .FirstOrDefaultAsync(u => u.Login == login && u.Password == password);

            if (user == null)
                return NotFound("Неверный логин или пароль");

            return Ok(user);
        }
    }
}