namespace Restaurant
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Restaurant res =new Restaurant("Foodies");


            res.add_menu_item(new MenuItem("Pizza", 120, "food"));
            res.add_menu_item(new MenuItem("Burger", 90, "food"));
            res.add_menu_item(new MenuItem("Cola", 30, "drink"));
            res.add_menu_item(new MenuItem("Cake", 50, "dessert"));

            res.ShowMenu();

           Customer cust1=new Customer("Mona", "010123456");
            res.register_customer(cust1);

            Order order1 = new Order(1);
            order1.add_item(new MenuItem("Pizza", 120, "food"));
            order1.add_item(new MenuItem("Cola", 30, "drink"));

            res.take_order(cust1,order1);

            cust1.show_orders();

            Order order2=new Order(2);
            order2.add_item(new MenuItem("Burger", 90, "food"));
            order2.add_item(new MenuItem("Cake", 50, "dessert"));

            res.take_order(cust1,order2);

            cust1.show_orders();

            Console.WriteLine($"Total Revenue: {res.calculate_revenue()} LE");
        }
    }
}
