using System;

class Program
{
    static void Main(string[] args)
    {
        // Collection of shapes with different colors and dimensions.
        List<Shape> shapes = new List<Shape>
        {
            new Square("red", 4),
            new Rectangle("blue", 5, 3),
            new Circle("green", 2)
        };

        // Shape's color and its calculated area.
        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"The {shape.GetColor()} shape has an area of {shape.GetArea():F2}.");
        }
    }
}