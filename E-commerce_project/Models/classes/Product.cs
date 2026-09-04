namespace E_commerce_project.models.classes
{
    public class Product
    {
        public System.Guid Id { get; set; }
        private double price;

        public string Name { get; set; }
        public double Price { get => price; set { if (value >= 0) price = value; } }

        public Product()
        {
            Id = System.Guid.NewGuid();
        }

        public Product(string name, double price) : this()
        {
            Name = name;
            Price = price;
        }

        public virtual double GetFinalPrice() => Price;
    }
}
