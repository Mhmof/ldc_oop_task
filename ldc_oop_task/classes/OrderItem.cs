namespace ldc_oop_task.classes
{
    public class OrderItem
    {
        public Product ProductItem { get; set; }
        public int Quantity { get; set; }

        public OrderItem(Product product, int quantity)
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
