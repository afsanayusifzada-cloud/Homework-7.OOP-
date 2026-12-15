#region Task 1
Student student1 = new Student("Ali", "Yaqublu", 19, "A-101");
Student student2 = new Student("Emma", "Yaqublu", 20, "B-202");
Student student3 = new Student("David", "Yolcuyev", 21, "C-303");

student1.PrintInfo();
student2.PrintInfo();
student3.PrintInfo();
#endregion

#region Task 2
Car car = new Car("Toyota", "Corolla", "White", 2022, 180);

car.Start();
car.ShowInfo();
car.Stop();
#endregion

#region Task 3
Rectangle rectangle = new Rectangle(5, 3);

Console.WriteLine("Area: " + rectangle.CalculateArea());
Console.WriteLine("Perimeter: " + rectangle.CalculatePerimeter());
#endregion

#region Task 4
Book book1 = new Book();
Book book2 = new Book("The Hobbit");
Book book3 = new Book("1984", "George Orwell", 328, 12.5);

book1.ShowInfo();
book2.ShowInfo();
book3.ShowInfo();
#endregion

#region Task 5
Employee employee1 = new Employee(1, "John Smith", 1500m, "IT");
Employee employee2 = new Employee(2, "Emma Brown", 1800m, "Finance");
Employee employee3 = new Employee(3, "David Wilson", 1200m, "Marketing");

employee1.ShowInfo();
employee2.ShowInfo();
employee3.ShowInfo();

employee1.IncreaseSalary(200m);
employee2.IncreaseSalary(300m);
employee3.IncreaseSalary(150m);

employee1.ShowInfo();
employee2.ShowInfo();
employee3.ShowInfo();
#endregion

#region Task 6
Circle circle = new Circle(5);

circle.ShowInfo();
#endregion

#region Task 7
BankAccount account1 = new BankAccount("AZ001", "John Smith", 500m);
BankAccount account2 = new BankAccount("AZ002", "Emma Brown", 1000m);

account1.Deposit(200m);
account1.Deposit(-50m);
account1.Withdraw(100m);
account1.Withdraw(900m);
account1.ShowBalance();

account2.Deposit(300m);
account2.Deposit(-20m);
account2.Withdraw(400m);
account2.Withdraw(2000m);
account2.ShowBalance();
#endregion

#region Task 8
Product product1 = new Product(1, "Laptop", 1200m, 10);

product1.Sell(3);
product1.Sell(20);
product1.Restock(5);
product1.ShowInfo();

Product product2 = new Product(2, "Mouse", 0m, 15);
Product product3 = new Product(3, "Keyboard", 45m, -5);
#endregion
