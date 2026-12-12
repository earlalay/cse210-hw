using System;

class Program
{
    static void Main(string[] args)
    {
        Product product1 = new Product("Toilet Paper", 12, 2.13, 2);
        Product product2 = new Product("Bread Flour", 25, 5.24, 1);
        Product product3 = new Product("Ornament", 156, 1.68, 4);
        Product product4 = new Product("Ankle Socks", 78, 3.12, 1);
        Product product5 = new Product("Desk Chair", 46, 25.00, 2);
        Product product6 = new Product("Apple", 2, .76, 6);

        Address address1 = new Address("123 Number Street", "Random City", "Idaho", "United States of America");
        Address address2 = new Address("456 Tree Avenue", "Springfun", "Oregon", "United States of America");
        Address address3 = new Address("789 Sunny Boulevard", "Riverflow", "Ontario", "Canada");

        Customer customer1 = new Customer("Jade Doe", address1);
        Customer customer2 = new Customer("Brandon Knight", address2);
        Customer customer3 = new Customer("Kate Montegue", address3);

        Order order1 = new Order(new List<Product>{product1, product2}, customer1);
        Order order2 = new Order(new List<Product>{product3, product4}, customer2);
        Order order3 = new Order(new List<Product>{product5, product6}, customer3);

        List<Order> orders = new List<Order>{order1, order2, order3};
        
        foreach (Order order in orders)
        {
            Console.WriteLine(order.ShippingLabel());
            Console.Write(order.PackingLabel());
            Console.WriteLine($"Total Price: {order.TotalPrice():F2}");
            Console.WriteLine();
        }
    }
}