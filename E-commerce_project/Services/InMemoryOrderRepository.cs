using System.Collections.Generic;
using E_commerce_project.models.classes;
using E_commerce_project.models.sup_classes;

namespace E_commerce_project.Services
{
    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders = new List<Order>();

        public InMemoryOrderRepository()
        {
            var customer = new Customer("mahmoud", "mmm@kkkk.com", "22st,giza");
            var phone = new PhysicalProduct("Smartphone", 800, 0.5);
            var ebook = new DigitalProduct("E-Book", 30, "http://download.com/ebook");

            var Order = new Order(customer);
            Order.AddItem(phone, 1);
            Order.AddItem(ebook, 2);

            _orders.Add(Order);
        }

        public IEnumerable<Order> GetAll() => _orders;

        public void Add(Order order) => _orders.Add(order);
    }
}
