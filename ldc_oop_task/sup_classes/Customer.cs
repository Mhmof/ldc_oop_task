using ldc_oop_task.classes;
using System;

namespace ldc_oop_task.sup_classes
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
