using E_commerce_project.models.sup_classes;

namespace E_commerce_project.models.classes
{
    public class Order
    {
        public System.Guid Id { get; set; }
        public Customer OrderUser { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        public double Total => CalculateTotal();

        public Order()
        {
            Id = System.Guid.NewGuid();
        }

        public Order(Customer user) : this()
        {
            OrderUser = user;
        }

        public void AddItem(Product product, int quantity)
        {
            Items.Add(new OrderItem(product, quantity));
        }

        public double CalculateTotal()
        {
            double total = 0;
            foreach (var item in Items) total += item.GetSubtotal();
            return total;
        }

        public void PrintOrderDetails()
        {
            OrderUser.DisplayUserType();
            Console.WriteLine("--- Order Items ---");
            foreach (var item in Items)
            {
                Console.WriteLine($"{item.ProductItem.Name} x{item.Quantity} - Subtotal: ${item.GetSubtotal()}");
            }
            Console.WriteLine($"Total: ${CalculateTotal()}");
        }
    }
}
