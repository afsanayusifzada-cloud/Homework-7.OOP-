class Product
{
    public int Id;
    public string Name;
    public decimal Price;
    public int Stock;

    public Product(int id, string name, decimal price, int stock)
    {
        Id = id;
        Name = name;

        if (price > 0)
        {
            Price = price;
        }
        else
        {
            Console.WriteLine("Error: price must be greater than zero.");
        }

        if (stock < 0)
        {
            Console.WriteLine("Error: stock cannot be negative.");
            Stock = 0;
        }
        else
        {
            Stock = stock;
        }
    }

    public void Sell(int quantity)
    {
        if (quantity <= 0)
        {
            Console.WriteLine("Error: quantity to sell must be greater than zero.");
        }
        else if (quantity > Stock)
        {
            Console.WriteLine("Error: not enough stock.");
        }
        else
        {
            Stock = Stock - quantity;
        }
    }

    public void Restock(int quantity)
    {
        if (quantity <= 0)
        {
            Console.WriteLine("Error: quantity to restock must be greater than zero.");
        }
        else
        {
            Stock = Stock + quantity;
        }
    }

    public decimal CalculateTotalValue()
    {
        return Price * Stock;
    }

    public void ShowInfo()
    {
        Console.WriteLine("Id: " + Id);
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Price: " + Price);
        Console.WriteLine("Stock: " + Stock);
        Console.WriteLine("Total value: " + CalculateTotalValue());
    }
}
