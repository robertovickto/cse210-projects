using System;

class Program

{

    static void Main(string[] args)

    {

        // First order

        Address firstAddress = new Address("123 Main Street", "New York", "NY", "USA");


        Customer firstCustomer = new Customer("John Smith", firstAddress);


        Order firstOrder = new Order(firstCustomer);


        Product foProduct1 = new Product("Agbada", "AG001", 150m, 1);

        Product foProduct2 = new Product("Kaftan", "KF002", 75m, 2);

        Product foProduct3 = new Product("Cap", "CP003", 20m, 3);

        firstOrder.AddProduct(foProduct1);

        firstOrder.AddProduct(foProduct2);

        firstOrder.AddProduct(foProduct3);


        // Second order

        Address secondAddress = new Address("45 Maryamu Street", "Kurudu", "Abuja", "Nigeria");


        Customer secondCustomer = new Customer("Roberto Vickto", secondAddress);


        Order secondOrder = new Order(secondCustomer);


        Product soProduct1 = new Product("Senator Wear", "SW004", 120m, 2);

        Product soProduct2 = new Product("Trouser", "TR005", 45m, 2);

        Product soProduct3 = new Product("Shirt", "SH006", 35m, 3);

        secondOrder.AddProduct(soProduct1);

        secondOrder.AddProduct(soProduct2);

        secondOrder.AddProduct(soProduct3);


        // Let's see if my code works


        Console.WriteLine("========== ORDER 1 ==========");

        Console.WriteLine();

        Console.WriteLine("SHIPPING LABEL:");

        Console.WriteLine();

        Console.WriteLine(firstOrder.ShippingLabel());

        Console.WriteLine();

        Console.WriteLine("PACKING LABEL:");

        Console.WriteLine();

        Console.WriteLine(firstOrder.PackingLabel());

        Console.WriteLine("TOTAL ORDER COST: $" + firstOrder.TotalOrderCost());

        Console.WriteLine();

        Console.WriteLine("TOTAL PRICE: $" + firstOrder.TotalPrice());


        Console.WriteLine();

        Console.WriteLine("========== ORDER 2 ==========");

        Console.WriteLine();

        Console.WriteLine("SHIPPING LABEL:");

        Console.WriteLine();

        Console.WriteLine(secondOrder.ShippingLabel());

        Console.WriteLine();

        Console.WriteLine("PACKING LABEL:");

        Console.WriteLine();

        Console.WriteLine(secondOrder.PackingLabel());

        Console.WriteLine("TOTAL ORDER COST: $" + secondOrder.TotalOrderCost());

        Console.WriteLine();

        Console.WriteLine("TOTAL PRICE: $" + secondOrder.TotalPrice());

    }

}
