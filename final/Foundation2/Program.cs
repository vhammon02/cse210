using System;

class Program
{
    static void Main(string[] args)
    {
        List<Order> orders = new List<Order>();

        orders.Add( new Order(
                        new Customer(
                            "Jon", 
                                new Address(
                                    "711 Maple Street", 
                                    "Muncie", 
                                    "Indiana", 
                                    "USA")), 
                                new List<Product>
                                {
                                    new Product("Lasagna Noodles", 010101, 3, 1),
                                    new Product("Meat Sauce", 010102, 2.5, 2),
                                    new Product("Mozzarella Cheese", 010103, 2, 2)
                                }
                            )
            
        );

        orders.Add( new Order(
                        new Customer(
                            "Bob the Builder", 
                                new Address(
                                    "Bob's Yard", 
                                    "Bobsville", 
                                    "Sunflower Valley", 
                                    "U.K.")), 
                                new List<Product>
                                {
                                    new Product("Hammer", 020101, 25, 1),
                                    new Product("Screw Driver", 020202, 3.5, 2),
                                    new Product("1lb Common Nails", 020203, 6.75, 3)
                                }
                            )
            
        );

        foreach (Order order in orders)
        {
            Console.WriteLine("Packing Label:");
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine("Shipping Label:");
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine($"Total Price: ${order.CalculateTotalCost():F2}");
            Console.WriteLine();
        }


    }
}
