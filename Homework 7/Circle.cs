class Circle
{
    public double Radius;

    public Circle(double radius)
    {
        Radius = radius;
    }

    public double CalculateArea()
    {
        return 3.14 * Radius * Radius;
    }

    public double CalculateCircumference()
    {
        return 2 * 3.14 * Radius;
    }

    public void ShowInfo()
    {
        Console.WriteLine("Radius: " + Radius);
        Console.WriteLine("Area: " + CalculateArea());
        Console.WriteLine("Circumference: " + CalculateCircumference());
    }
}
