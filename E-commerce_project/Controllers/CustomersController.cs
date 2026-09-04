using Microsoft.AspNetCore.Mvc;
using E_commerce_project.Data;
using E_commerce_project.models.sup_classes;

namespace E_commerce_project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public CustomersController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var customers = _db.Customers.ToList();
            return Ok(customers);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(System.Guid id)
        {
            var customer = _db.Customers.Find(id);
            if (customer == null) return NotFound();
            return Ok(customer);
        }

        [HttpPut("{id}")]
        public IActionResult Update(System.Guid id, [FromBody] Customer updated)
        {
            if (updated == null || id != updated.Id) return BadRequest();
            var existing = _db.Customers.Find(id);
            if (existing == null) return NotFound();
            existing.Name = updated.Name;
            existing.Email = updated.Email;
            existing.ShippingAddress = updated.ShippingAddress;
            _db.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(System.Guid id)
        {
            var existing = _db.Customers.Find(id);
            if (existing == null) return NotFound();
            _db.Customers.Remove(existing);
            _db.SaveChanges();
            return NoContent();
        }
        [HttpPost]
        public IActionResult Create([FromBody] Customer customer)
        {
            if (customer == null) return BadRequest();
            _db.Customers.Add(customer);
            _db.SaveChanges();
            return CreatedAtAction(nameof(GetAll), null, customer);
        }
    }
}
