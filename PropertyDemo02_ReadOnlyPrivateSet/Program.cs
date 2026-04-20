Employee employee = new Employee(1001, "Daniel Carter", 4200.00m);

Console.WriteLine("Initial Employee Details");
Console.WriteLine($"Id: {employee.Id}");
Console.WriteLine($"Name: {employee.Name}");
Console.WriteLine($"Salary: {employee.Salary:C}");
Console.WriteLine();

Console.WriteLine("Applying a salary raise of 350.00...");
employee.RaiseSalary(350.00m);
Console.WriteLine();

Console.WriteLine("Updated Employee Details");
Console.WriteLine($"Id: {employee.Id}");
Console.WriteLine($"Name: {employee.Name}");
Console.WriteLine($"Salary: {employee.Salary:C}");

class Employee
{
    // A get-only property is useful when a value should be assigned once
    // and then stay unchanged for the lifetime of the object.
    public int Id { get; }

    // A private setter allows other code to read the value,
    // but only this class can change it.
    public string Name { get; private set; }

    // A private setter protects Salary so outside code cannot bypass
    // business rules by assigning any value it wants.
    public decimal Salary { get; private set; }

    public Employee(int id, string name, decimal salary)
    {
        Id = id;
        Name = name;
        Salary = salary;
    }

    public void RaiseSalary(decimal amount)
    {
        // Business rules should live inside the class so object state
        // stays valid and outside code cannot skip the checks.
        if (amount <= 0)
        {
            Console.WriteLine("Raise amount must be positive.");
            return;
        }

        Salary += amount;
    }
}
