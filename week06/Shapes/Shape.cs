// Properties and behavior of a shape.
public class Shape
{
    //Color of the shape.
    private string _color;

    // Creating a shape with the specified color.
    public Shape(string color)
    {
        _color = color;
    }

    // Returning the shape's color.
    public string GetColor()
    {
        return _color;
    }

    // Changing the shape's color.
    public void SetColor(string color)
    {
        _color = color;
    }

    // Provides the default area for shapes that do not override this method.
    public virtual double GetArea()
    {
        return 0;
    }
}
