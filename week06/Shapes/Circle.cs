// Representing a circle with a specified radius.
public class Circle : Shape
{
    // Storing the distance from the center of the circle to its edge.
    private double _radius;

    // Creating a circle with a color and radius.
    public Circle(string color, double radius) : base(color)
    {
        _radius = radius;
    }

    // Calculating the circle's area.
    public override double GetArea()
    {
        return Math.PI * _radius * _radius;
    }
}
