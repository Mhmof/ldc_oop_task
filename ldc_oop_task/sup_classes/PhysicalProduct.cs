using ldc_oop_task.classes;

namespace ldc_oop_task.sup_classes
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
