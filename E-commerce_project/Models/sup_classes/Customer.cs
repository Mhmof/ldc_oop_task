using E_commerce_project.models.classes;
using System;

namespace E_commerce_project.models.sup_classes
{
    public class Customer : User
    {
        public string ShippingAddress { get; set; }

        public Customer(string name, string email, string address) : base(name, email)
        {
            ShippingAddress = address;
        }

        public override void DisplayUserType()
        {
            Console.WriteLine($"Customer Account: {Name} ({Email})");
        }
    }
}
