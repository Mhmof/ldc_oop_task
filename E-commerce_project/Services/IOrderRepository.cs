using System.Collections.Generic;
using E_commerce_project.models.classes;

namespace E_commerce_project.Services
{
    public interface IOrderRepository
    {
        IEnumerable<Order> GetAll();
        void Add(Order order);
    }
}
