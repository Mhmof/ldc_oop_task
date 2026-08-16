namespace E_commerce_project.models.classes
{
    public class Order
    {
        public User OrderUser { get; set; }
        private List<OrderItem> items = new List<OrderItem>();
        public IReadOnlyList<OrderItem> Items => items.AsReadOnly();

        public double Total => CalculateTotal();

        public Order(User user)
        {
            OrderUser = user;
        }

        public void AddItem(Product product, int quantity)
        {
            items.Add(new OrderItem(product, quantity));
        }

        public double CalculateTotal()
        {
            double total = 0;
            foreach (var item in items) total += item.GetSubtotal();
            return total;
        }

        public void PrintOrderDetails()
        {
            OrderUser.DisplayUserType();
            Console.WriteLine("--- Order Items ---");
            foreach (var item in items)
            {
                Console.WriteLine($"{item.ProductItem.Name} x{item.Quantity} - Subtotal: ${item.GetSubtotal()}");
            }
            Console.WriteLine($"Total: ${CalculateTotal()}");
        }
    }
}
