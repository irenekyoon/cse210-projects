using System;

class Program
{
    static void Main(string[] args)
    {

        Console.WriteLine("Hello World! This is the Shapes Project.");
        Square square = new Square("red", 4);
        Console.WriteLine($"The color of the square is {square.GetColor()}");
        Console.WriteLine($"The area of the square is {square.GetArea()} cm");

        Rectangle rectangle = new Rectangle("blue", 5, 2);
        Console.WriteLine($"The color of the rectangle is {rectangle.GetColor()}");
        Console.WriteLine($"The area of the rectangle is {rectangle.GetArea()} cm");

        Circle circle = new Circle("pink", 3);
        Console.WriteLine($"The color of the circle is {circle.GetColor()}");
        Console.WriteLine($"The area of the circle is {circle.GetArea()} cm");

        Console.WriteLine();
        List<Shape> shapes = new List<Shape>();
        shapes.Add(square);
        shapes.Add(rectangle);
        shapes.Add(circle);
        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"This shape is {shape.GetColor()}. Its area is {shape.GetArea()} cm");
        }
    }
}