using E_commerce_project.models.classes;

namespace E_commerce_project.models.sup_classes
{
    public class PhysicalProduct : Product
    {
        public double Weight { get; set; }

        public PhysicalProduct(string name, double price, double weight) : base(name, price)
        {
            Weight = weight;
        }

        public override double GetFinalPrice()
        {
            double shippingFee = Weight * 5;
            return Price + shippingFee;
        }
    }
}
