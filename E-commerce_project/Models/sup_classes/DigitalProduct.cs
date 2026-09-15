using E_commerce_project.models.classes;

namespace E_commerce_project.models.sup_classes
{
    public class DigitalProduct : Product
    {
        public string DownloadLink { get; set; }

        public DigitalProduct(string name, double price, string downloadLink) : base(name, price)
        {
            DownloadLink = downloadLink;
        }

        public override double GetFinalPrice()
        {
            return Price * 0.9;
        }
    }
}
