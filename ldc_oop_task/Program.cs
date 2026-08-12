using ldc_oop_task.classes;
using ldc_oop_task.sup_classes;
using System;
using System.Collections.Generic;

namespace ldc_oop_task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Customer customer = new Customer("mahmoud", "mmm@kkkk.com", "22st,giza");

            Product phone = new PhysicalProduct("Smartphone", 800, 0.5);
            Product ebook = new DigitalProduct("E-Book", 30, "http://download.com/ebook");

            Order order = new Order(customer);
            order.AddItem(phone, 1);
            order.AddItem(ebook, 2);

            order.PrintOrderDetails();
        }
    }
}
