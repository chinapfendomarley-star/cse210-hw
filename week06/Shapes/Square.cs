// Represents a square with four equal sides.
public class Square : Shape
{
    // Storing the length of one side of the square.
    private double _side;

    // Creating a square with a color and side length.
    public Square(string color, double side) : base(color)
    {
        _side = side;
    }

    // Calculating the square's area.
    public override double GetArea()
    {
        return _side * _side;
    }
}
