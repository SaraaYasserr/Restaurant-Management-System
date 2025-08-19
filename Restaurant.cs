using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant
{
    internal class Restaurant
    {
        public string Name = "";
        private List<MenuItem> _menu = new List<MenuItem>();
        private List<Order> _orders = new List<Order>();
        private List<Customer> _customers = new List<Customer>();

        public Restaurant(string name) {
            Name = name; }
            

        
        public void add_menu_item(MenuItem item)
        {
            _menu.Add(item);
        }
        public void register_customer(Customer customer)
        {
            _customers.Add(customer);
        }

        public void take_order(Customer customer,Order order)
        {
            customer.place_order(order);
            _orders.Add(order);
        }

        public void ShowMenu()
        {
            Console.WriteLine($"--- {Name} Menu ---");
            foreach (var item in _menu)
                item.display_info();
            Console.WriteLine();
        }

        public void ShowAllOrders()
        {
            Console.WriteLine("--- All Orders ---");
            foreach (var order in _orders)
                order.show_order();
        }
        public double calculate_revenue()
        {
            double revenue = 0;
            foreach (var order in _orders)
                revenue += order.calculate_total();
            return revenue;

        }
    }
}
