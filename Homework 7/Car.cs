class Car
{
    public string Brand;
    public string Model;
    public string Color;
    public int Year;
    public int Speed;

    public Car(string brand, string model, string color, int year, int speed)
    {
        Brand = brand;
        Model = model;
        Color = color;
        Year = year;
        Speed = speed;
    }

    public void Start()
    {
        Console.WriteLine("The car has started.");
    }

    public void Stop()
    {
        Console.WriteLine("The car has stopped.");
    }

    public void ShowInfo()
    {
        Console.WriteLine("Brand: " + Brand);
        Console.WriteLine("Model: " + Model);
        Console.WriteLine("Color: " + Color);
        Console.WriteLine("Year: " + Year);
        Console.WriteLine("Speed: " + Speed);
    }
}
