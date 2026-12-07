using System;

class Program

{

    static void Main(string[] args)

    {

        Console.WriteLine("Hello World! This is the Shapes Project.");

        Console.WriteLine("");

        List<Shape> shapes = new List<Shape>();

        Square square = new Square("Green", 5.5);

        Rectangle rectangle = new Rectangle("Blue", 10.3, 15.2);

        Circle circle = new Circle("Red", 4.5);

        shapes.Add(square);

        shapes.Add(rectangle);

        shapes.Add(circle);

        foreach (Shape shape in shapes)

        {

            Console.WriteLine($"Color: {shape.GetColor()}");

            Console.WriteLine($"Area: {shape.GetArea()}");

            Console.WriteLine("");

        }
    }

}