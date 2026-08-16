using E_commerce_project.models.classes;
using E_commerce_project.Services;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce_project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;

        public OrdersController(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        [HttpGet]
        public IActionResult GetAllOrders()
        {
            var orders = _orderRepository.GetAll();
            return Ok(orders);
        }

    }
}
