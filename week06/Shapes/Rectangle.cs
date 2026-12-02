// Representing a rectangle with a width and height.
public class Rectangle : Shape
{
    // Storing the rectangle's width and height.
    private double _width;
    private double _height;

    // Creating a rectangle with a color, width, and height.
    public Rectangle(string color, double width, double height) : base(color)
    {
        _width = width;
        _height = height;
    }

    // Calculating the rectangle's area.
    public override double GetArea()
    {
        return _width * _height;
    }
}
