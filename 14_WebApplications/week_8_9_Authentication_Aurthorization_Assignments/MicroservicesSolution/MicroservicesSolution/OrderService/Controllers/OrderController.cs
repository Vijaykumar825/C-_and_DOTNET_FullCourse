using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Data;
using OrderService.Models;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly OrderDbContext _context;

        public OrderController(OrderDbContext context)
        {
            _context = context;
        }

        // 🔐 PLACE ORDER
        [Authorize]
        [HttpPost]
        public IActionResult PlaceOrder(Order order)
        {
            order.Status = "Placed";

            _context.Orders.Add(order);
            _context.SaveChanges();

            return Ok(order);
        }

        // 🌐 TRACK ORDER STATUS
        [HttpGet("{id}")]
        public IActionResult TrackOrder(int id)
        {
            var order = _context.Orders.Find(id);

            if (order == null)
                return NotFound("Order not found");

            return Ok(order);
        }

        // 🌐 GET ALL ORDERS
        [HttpGet]
        public IActionResult GetOrders()
        {
            return Ok(_context.Orders.ToList());
        }

        // 🔐 UPDATE STATUS (Optional)
        [Authorize]
        [HttpPut("{id}")]
        public IActionResult UpdateStatus(int id, string status)
        {
            var order = _context.Orders.Find(id);

            if (order == null)
                return NotFound();

            order.Status = status;
            _context.SaveChanges();

            return Ok(order);
        }
    }
}