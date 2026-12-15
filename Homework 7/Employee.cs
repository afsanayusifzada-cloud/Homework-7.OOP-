class Employee
{
    public int Id;
    public string FullName;
    public decimal Salary;
    public string Department;

    public Employee(int id, string fullName, decimal salary, string department)
    {
        Id = id;
        FullName = fullName;
        Salary = salary;
        Department = department;
    }

    public void IncreaseSalary(decimal amount)
    {
        Salary = Salary + amount;
    }

    public decimal CalculateAnnualSalary()
    {
        return Salary * 12;
    }

    public void ShowInfo()
    {
        Console.WriteLine("Id: " + Id);
        Console.WriteLine("Full name: " + FullName);
        Console.WriteLine("Salary: " + Salary);
        Console.WriteLine("Department: " + Department);
        Console.WriteLine("Annual salary: " + CalculateAnnualSalary());
        Console.WriteLine();
    }
}
