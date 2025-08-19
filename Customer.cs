using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant
{
    internal class Customer
    {
        public string Name="";
        public string Phone="";
        private List<Order> orders=new List<Order>();


        public Customer (string name,string phone)
        {
            Name = name;
            Phone = phone;
            
        }
       public void place_order(Order order)
        {
            orders.Add(order);
            Console.WriteLine($"{Name} placed order #{order.Id}");
        }
        public void show_orders()
        {
            Console.WriteLine($"Orders for {Name}:");
            foreach (var order in orders)
               order.show_order();

        }

    }
}
