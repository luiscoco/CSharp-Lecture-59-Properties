BadExample bad = new BadExample();
bad.Name = "Olivia";
bad.Age = 28;

GoodExample good = new GoodExample
{
    Name = "Olivia",
    Age = 28
};

Console.WriteLine("BadExample with public fields");
Console.WriteLine($"Name: {bad.Name}");
Console.WriteLine($"Age: {bad.Age}");
Console.WriteLine();

Console.WriteLine("GoodExample with properties");
Console.WriteLine($"Name: {good.Name}");
Console.WriteLine($"Age: {good.Age}");
Console.WriteLine();
Console.WriteLine("Summary: fields expose raw data directly, while properties provide a safer and more flexible design.");

class BadExample
{
    // Public fields expose data directly and cannot easily add validation later.
    public string Name = string.Empty;
    public int Age;
}

class GoodExample
{
    // Properties are preferred in professional C# code because they support
    // validation, read-only access, and other logic without changing usage.
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
}
