using Microsoft.AspNetCore.Mvc;
using E_commerce_project.Data;
using E_commerce_project.models.classes;

namespace E_commerce_project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public ProductsController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var products = _db.Products.ToList();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(System.Guid id)
        {
            var product = _db.Products.Find(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpPut("{id}")]
        public IActionResult Update(System.Guid id, [FromBody] Product updated)
        {
            if (updated == null || id != updated.Id) return BadRequest();
            var existing = _db.Products.Find(id);
            if (existing == null) return NotFound();
            existing.Name = updated.Name;
            existing.Price = updated.Price;
            _db.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(System.Guid id)
        {
            var existing = _db.Products.Find(id);
            if (existing == null) return NotFound();
            _db.Products.Remove(existing);
            _db.SaveChanges();
            return NoContent();
        }
        [HttpPost]
        public IActionResult Create([FromBody] Product product)
        {
            if (product == null) return BadRequest();
            _db.Products.Add(product);
            _db.SaveChanges();
            return CreatedAtAction(nameof(GetAll), null, product);
        }
    }
}
