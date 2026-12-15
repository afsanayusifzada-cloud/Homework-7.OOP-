
 class Student
{
    public string FirstName;
    public string LastName;
    public int Age;
    public string GroupName;

    public Student(string firstName, string lastName, int age, string groupName)
    {
        FirstName = firstName;
        LastName = lastName;
        Age = age;
        GroupName = groupName;
    }

    public void PrintInfo()
    {
        Console.WriteLine("First name: " + FirstName);
        Console.WriteLine("Last name: " + LastName);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Group: " + GroupName);
        Console.WriteLine();
    }
}


