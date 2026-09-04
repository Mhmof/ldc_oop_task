using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using E_commerce_project.Data;
using E_commerce_project.models.classes;

namespace E_commerce_project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public OrdersController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult GetAllOrders()
        {
            var orders = _db.Orders
                .Include(o => o.Items)
                    .ThenInclude(i => i.ProductItem)
                .Include(o => o.OrderUser)
                .ToList();

            return Ok(orders);
        }

        [HttpGet("{id}")]
        public IActionResult GetOrderById(System.Guid id)
        {
            var order = _db.Orders
                .Include(o => o.Items).ThenInclude(i => i.ProductItem)
                .Include(o => o.OrderUser)
                .FirstOrDefault(o => o.Id == id);

            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateOrder(System.Guid id, [FromBody] Order updated)
        {
            if (updated == null || id != updated.Id) return BadRequest();

            var existing = _db.Orders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.Id == id);

            if (existing == null) return NotFound();

            // Update scalar properties
            existing.OrderUser = updated.OrderUser ?? existing.OrderUser;

            // Replace items (simple strategy)
            existing.Items.Clear();
            if (updated.Items != null)
            {
                foreach (var it in updated.Items)
                {
                    if (it.Id == System.Guid.Empty) it.Id = System.Guid.NewGuid();
                    existing.Items.Add(it);
                }
            }

            _db.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(System.Guid id)
        {
            var existing = _db.Orders.Find(id);
            if (existing == null) return NotFound();
            _db.Orders.Remove(existing);
            _db.SaveChanges();
            return NoContent();
        }

        [HttpPost]
        public IActionResult CreateOrder([FromBody] Order order)
        {
            if (order == null) return BadRequest();

            if (order.Id == System.Guid.Empty) order.Id = System.Guid.NewGuid();

            if (order.Items != null)
            {
                foreach (var it in order.Items)
                {
                    if (it.Id == System.Guid.Empty) it.Id = System.Guid.NewGuid();
                }
            }

            _db.Orders.Add(order);
            _db.SaveChanges();

            return CreatedAtAction(nameof(GetAllOrders), null, order);
        }
    }
}
