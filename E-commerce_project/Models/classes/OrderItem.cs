namespace E_commerce_project.models.classes
{
    public class OrderItem
    {
        public System.Guid Id { get; set; }
        public System.Guid OrderId { get; set; }
        public Order? Order { get; set; }
        public Product ProductItem { get; set; }
        public int Quantity { get; set; }

        public OrderItem()
        {
            Id = System.Guid.NewGuid();
        }

        public OrderItem(Product product, int quantity) : this()
        {
            ProductItem = product;
            Quantity = quantity;
        }

        public double GetSubtotal()
        {
            return ProductItem.GetFinalPrice() * Quantity;
        }
    }
}
