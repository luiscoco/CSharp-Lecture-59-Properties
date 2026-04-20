// A field stores data directly.
// Example field: public string Name;
//
// A property provides controlled access to data.
// Example property: public string Name { get; set; }
//
// Properties are better than public fields because we can add validation
// or other logic later without changing how the class is used.

Student student = new Student
{
    Name = "Mia Johnson",
    Age = 20,
    Course = "Computer Science"
};

Console.WriteLine("Student Information");
Console.WriteLine($"Name: {student.Name}");
Console.WriteLine($"Age: {student.Age}");
Console.WriteLine($"Course: {student.Course}");
Console.WriteLine();
Console.WriteLine("This project demonstrates auto-implemented properties.");

class Student
{
    // Auto-implemented properties are the simplest way to expose values.
    // C# creates the private storage behind the scenes for us.
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Course { get; set; } = string.Empty;
}
