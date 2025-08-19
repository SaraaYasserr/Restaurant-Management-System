using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant
{
    internal class Order
    {
        public int Id ;
        private List<MenuItem> items=new List<MenuItem>() ;
        

        public Order(int id)
        {
            Id = id;
     
        }

        public void add_item( MenuItem item)
        {
            items.Add(item);
        }
        public void remove_item(MenuItem item)
        {
            items.Remove(item);

        }

        public double calculate_total() { 
            double total = 0;
            foreach (var item in items) 
                total += item.Price;
            
            return total;
            
        
        }
        public void show_order() {

            Console.WriteLine($"--- order #{Id} ---");
            foreach (var item in items)
                item.display_info();
            Console.WriteLine($"Total: {calculate_total()} LE\n");
        }
    }
}
