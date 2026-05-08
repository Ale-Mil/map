using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shop2bootsApi.Models;

namespace shop2bootsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly BootsCompanyContext _context;

        public OrdersController(BootsCompanyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> GetOrders()
        {
            var composionOrders = await _context.ComposionOrders
                .Include(co => co.OrderFkNavigation)
                    .ThenInclude(o => o.OrderPointFkNavigation)
                .Include(co => co.ProductFkNavigation)
                .OrderByDescending(co => co.OrderFkNavigation.DataOrder)
                .ToListAsync();

            var options = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles,
                PropertyNameCaseInsensitive = true
            };

            return new JsonResult(composionOrders, options);
        }

        [HttpPost]
        public async Task<ActionResult> CreateOrder([FromBody] OrderDto dto)
        {
            var orderPoint = new OrderPoint
            {
                Id = 0,
                PostalCode = 000000,
                City = dto.City,
                Address = dto.Address
            };
            _context.OrderPoints.Add(orderPoint);
            await _context.SaveChangesAsync();

            var order = new Order
            {
                Id = 0,
                DataOrder = dto.DataOrder,
                DeliveryDate = dto.DeliveryDate,
                OrderPointFk = orderPoint.Id,
                Code = new Random().Next(100000, 999999),
                Status = dto.Status
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            var composionOrder = new ComposionOrder
            {
                Id = 0,
                OrderFk = order.Id,
                Articul = dto.Articul,
                Quantity = dto.Quantity,
                ProductFk = dto.ProductFk
            };
            _context.ComposionOrders.Add(composionOrder);
            await _context.SaveChangesAsync();

            return Ok(order);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, [FromBody] OrderDto dto)
        {
            var order = await _context.Orders
                .Include(o => o.OrderPointFkNavigation)
                .Include(o => o.ComposionOrders)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            order.Status = dto.Status;
            order.DataOrder = dto.DataOrder;
            order.DeliveryDate = dto.DeliveryDate;

            if (order.OrderPointFkNavigation != null)
            {
                order.OrderPointFkNavigation.City = dto.City;
                order.OrderPointFkNavigation.Address = dto.Address;
            }

            if (order.ComposionOrders.Any())
            {
                var co = order.ComposionOrders.First();
                co.Articul = dto.Articul;
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.ComposionOrders)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            _context.ComposionOrders.RemoveRange(order.ComposionOrders);
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    public class OrderDto
    {
        public string Articul { get; set; } = "";
        public string Status { get; set; } = "";
        public string City { get; set; } = "";
        public string Address { get; set; } = "";
        public DateOnly DataOrder { get; set; }
        public DateOnly? DeliveryDate { get; set; }
        public int Quantity { get; set; } = 1;
        public int ProductFk { get; set; } = 1;
    }
}