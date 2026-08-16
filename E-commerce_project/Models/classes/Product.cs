namespace E_commerce_project.models.classes
{
    public class Product
    {
        private double price;

        public string Name { get; set; }
        public double Price { get => price; set { if (value >= 0) price = value; } }

        public Product(string name, double price)
        {
            Name = name;
            Price = price;
        }

        public virtual double GetFinalPrice() => Price;
    }
}
