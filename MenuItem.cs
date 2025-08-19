using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant
{
    internal class MenuItem
    {
        private string _name;
        private double _price;
        private string _category;

        public MenuItem(string name, int price, string category)
        {
            Name = name;
            Price = price;
            Category = category;

        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public double Price
        {
            get { return _price; }
            set { _price = value; }
        }

        public string Category
        {
            get { return _category; }
            set { _category = value; }
        }

         public void display_info()
        {
            System.Console.WriteLine($" the Name is {Name} the  Price is {Price} and category is {Category}");
        }

    }
}
