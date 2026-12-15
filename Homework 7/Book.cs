class Book
{
    public string Title;
    public string Author;
    public int PageCount;
    public double Price;

    public Book()
    {
    }

    public Book(string title)
    {
        Title = title;
    }

    public Book(string title, string author, int pageCount, double price)
    {
        Title = title;
        Author = author;
        PageCount = pageCount;
        Price = price;
    }

    public void ShowInfo()
    {
        Console.WriteLine("Title: " + Title);
        Console.WriteLine("Author: " + Author);
        Console.WriteLine("Page count: " + PageCount);
        Console.WriteLine("Price: " + Price);
        Console.WriteLine();
    }
}
