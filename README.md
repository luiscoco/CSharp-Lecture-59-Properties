# Lecture 59 - Properties Sample Solutions

This folder contains 12 separate C# .NET 10 console projects for teaching properties in a step-by-step way.

Each project is focused on one property-related concept:

1. `PropertyDemo01_AutoProperties`
2. `PropertyDemo02_ReadOnlyPrivateSet`
3. `PropertyDemo03_BackingField`
4. `PropertyDemo04_PropertyValidation`
5. `PropertyDemo05_ComputedProperty`
6. `PropertyDemo06_ExpressionBodiedProperties`
7. `PropertyDemo07_InitProperties`
8. `PropertyDemo08_RequiredProperties`
9. `PropertyDemo09_EncapsulationWithProperties`
10. `PropertyDemo10_FieldsVsProperties`
11. `PropertyDemo11_StudentReport`
12. `PropertyDemo12_ChallengeProperties`

All projects use simple top-level `Program.cs` files so beginners can read the code from top to bottom without extra setup.

## How to Run a Project

Open a terminal in this lecture folder, then run:

```powershell
cd .\PropertyDemo01_AutoProperties
dotnet run
```

Replace the folder name with any other project you want to try.

## Project Guide

### 1. PropertyDemo01_AutoProperties

File: [`PropertyDemo01_AutoProperties/Program.cs`](./PropertyDemo01_AutoProperties/Program.cs)

This project introduces auto-implemented properties using a `Student` class.

```csharp
class Student
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Course { get; set; } = string.Empty;
}
```

Explanation:

- These are auto-implemented properties because C# creates the hidden storage automatically.
- This is simpler than writing private fields and full `get` / `set` blocks by hand.
- The example also compares a field and a property in comments to show why properties are safer and more flexible.

In `Program.cs`, one `Student` object is created, values are assigned, and the values are printed clearly to the console.

### 2. PropertyDemo02_ReadOnlyPrivateSet

File: [`PropertyDemo02_ReadOnlyPrivateSet/Program.cs`](./PropertyDemo02_ReadOnlyPrivateSet/Program.cs)

This project teaches how to protect object state using a constructor, a get-only property, and private setters.

```csharp
class Employee
{
    public int Id { get; }
    public string Name { get; private set; }
    public decimal Salary { get; private set; }
}
```

Explanation:

- `Id { get; }` can be assigned in the constructor and then stays read-only.
- `private set;` means outside code can read the property, but only the class itself can change it.
- This supports encapsulation because salary changes should happen through business logic, not direct outside assignment.

The project also includes:

```csharp
public void RaiseSalary(decimal amount)
{
    if (amount <= 0)
    {
        Console.WriteLine("Raise amount must be positive.");
        return;
    }

    Salary += amount;
}
```

This method shows that important rules should stay inside the class instead of being bypassed from outside.

### 3. PropertyDemo03_BackingField

File: [`PropertyDemo03_BackingField/Program.cs`](./PropertyDemo03_BackingField/Program.cs)

This project introduces a full property with a private backing field.

```csharp
private decimal _balance;

public decimal Balance
{
    get
    {
        return _balance;
    }
    set
    {
        if (value < 0)
        {
            Console.WriteLine("Invalid balance. Balance cannot be negative.");
            return;
        }

        _balance = value;
    }
}
```

Explanation:

- `_balance` is the backing field, which is the real variable storing the value.
- `Balance` is the public property used to access that field.
- A full property is needed when you want validation or other logic inside `get` or `set`.

The console output walks through one valid assignment and one invalid assignment so students can see the effect step by step.

### 4. PropertyDemo04_PropertyValidation

File: [`PropertyDemo04_PropertyValidation/Program.cs`](./PropertyDemo04_PropertyValidation/Program.cs)

This project teaches validation inside properties using a `Product` class.

```csharp
private decimal _price;
private int _stock;

public decimal Price
{
    get
    {
        return _price;
    }
    set
    {
        if (value < 0)
        {
            Console.WriteLine("Warning: Price cannot be less than 0. The old value was kept.");
            return;
        }

        _price = value;
    }
}
```

Explanation:

- The class uses backing fields because validation is needed before storing values.
- If invalid data is assigned, the previous valid value remains unchanged.
- This helps keep the object consistent and avoids impossible states such as a negative price or negative stock.

The same pattern is used for `Stock`, and the final console output shows the object state after both valid and invalid assignments.

### 5. PropertyDemo05_ComputedProperty

File: [`PropertyDemo05_ComputedProperty/Program.cs`](./PropertyDemo05_ComputedProperty/Program.cs)

This project introduces a computed read-only property.

```csharp
class Rectangle
{
    public double Width { get; set; }
    public double Height { get; set; }
    public double Area => Width * Height;
}
```

Explanation:

- `Area` is not stored separately.
- Instead, it is calculated every time from `Width` and `Height`.
- This avoids duplicate data and prevents inconsistencies such as changing width but forgetting to update area.

This is a good beginner example of why computed properties are often better than storing derived values manually.

### 6. PropertyDemo06_ExpressionBodiedProperties

File: [`PropertyDemo06_ExpressionBodiedProperties/Program.cs`](./PropertyDemo06_ExpressionBodiedProperties/Program.cs)

This project teaches expression-bodied properties with a `Temperature` class.

```csharp
class Temperature
{
    public double Celsius { get; set; }
    public double Fahrenheit => (Celsius * 9 / 5) + 32;
    public double Kelvin => Celsius + 273.15;
}
```

Explanation:

- Expression-bodied properties use the `=>` syntax for short read-only calculations.
- They are useful when the logic is simple and easy to understand in one line.
- `Fahrenheit` and `Kelvin` are both derived from `Celsius`, so no extra storage is necessary.

The console output prints all three temperature values in a modern, readable format.

### 7. PropertyDemo07_InitProperties

File: [`PropertyDemo07_InitProperties/Program.cs`](./PropertyDemo07_InitProperties/Program.cs)

This project teaches init-only properties using a `UserProfile` class.

```csharp
class UserProfile
{
    public string UserName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}
```

Explanation:

- `init` means the property can be assigned during object creation.
- After the object is created, those values cannot be changed with normal assignment.
- This is useful when data should be set once at creation time and then remain fixed.

The project creates the object using object initializer syntax, which is the most common way to demonstrate `init` properties.

### 8. PropertyDemo08_RequiredProperties

File: [`PropertyDemo08_RequiredProperties/Program.cs`](./PropertyDemo08_RequiredProperties/Program.cs)

This project focuses on required properties in modern C#.

```csharp
class Customer
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? Phone { get; set; }
}
```

Explanation:

- `required` tells the compiler that these properties must be assigned when creating the object.
- This helps prevent partially initialized objects.
- It improves safety because missing important values is caught earlier.

The sample creates a valid `Customer` object using object initializer syntax and then prints the values to the console.

### 9. PropertyDemo09_EncapsulationWithProperties

File: [`PropertyDemo09_EncapsulationWithProperties/Program.cs`](./PropertyDemo09_EncapsulationWithProperties/Program.cs)

This project shows how properties and methods work together for encapsulation.

```csharp
class Door
{
    public bool IsOpen { get; private set; }

    public void Open()
    {
        IsOpen = true;
    }

    public void Close()
    {
        IsOpen = false;
    }
}
```

Explanation:

- `IsOpen` can be read publicly, but only the class can change it because the setter is private.
- `Open()` and `Close()` express real actions more clearly than allowing outside code to assign `true` or `false` directly.
- This is a clean example of how encapsulation protects state and improves readability.

The console output shows the initial state, then the state after opening and closing the door.

### 10. PropertyDemo10_FieldsVsProperties

File: [`PropertyDemo10_FieldsVsProperties/Program.cs`](./PropertyDemo10_FieldsVsProperties/Program.cs)

This project compares public fields with properties directly.

```csharp
class BadExample
{
    public string Name = string.Empty;
    public int Age;
}

class GoodExample
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
}
```

Explanation:

- `BadExample` exposes raw data directly with public fields.
- `GoodExample` uses properties, which is the preferred approach in professional C# code.
- Properties are more flexible because validation, access control, and computed logic can be added later without changing how the class is used.

The console output prints both objects and ends with a short summary comparing the two designs.

### 11. PropertyDemo11_StudentReport

File: [`PropertyDemo11_StudentReport/Program.cs`](./PropertyDemo11_StudentReport/Program.cs)

This mini project combines simple properties with computed properties in a realistic example.

```csharp
class StudentReport
{
    public string StudentName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public double ExamScore { get; set; }
    public double ProjectScore { get; set; }

    public double FinalScore => (ExamScore * 0.7) + (ProjectScore * 0.3);
    public string Result => FinalScore >= 5 ? "Pass" : "Fail";
}
```

Explanation:

- `StudentName`, `Subject`, `ExamScore`, and `ProjectScore` are simple properties that store input data.
- `FinalScore` is a computed property based on weighted scores.
- `Result` is another computed property based on `FinalScore`.

This project is useful because students can see how properties make a class readable while keeping derived results easy to maintain.

### 12. PropertyDemo12_ChallengeProperties

File: [`PropertyDemo12_ChallengeProperties/Program.cs`](./PropertyDemo12_ChallengeProperties/Program.cs)

This challenge project combines simple properties, validated properties, and a computed property in one class.

```csharp
public int Year
{
    get
    {
        return _year;
    }
    set
    {
        int currentYear = DateTime.Now.Year;

        if (value < 1900 || value > currentYear)
        {
            Console.WriteLine($"Invalid year. Year must be between 1900 and {currentYear}.");
            return;
        }

        _year = value;
    }
}
```

It also includes a computed category:

```csharp
public string Category =>
    Mileage < 1000 ? "New" :
    Mileage <= 100000 ? "Used" :
    "High Mileage";
```

Explanation:

- `Brand` and `Model` are simple auto-implemented properties.
- `Year` and `Mileage` use validation logic before saving data.
- `Category` is computed from `Mileage`, so it updates automatically when mileage changes.

This is the most complete example in the lecture because it shows how different property styles can work together in one realistic class.

## Teaching Notes

These projects are designed to be taught in this order:

1. Start with auto-properties.
2. Move to restricted setters and read-only access.
3. Introduce backing fields and validation.
4. Show derived values with computed and expression-bodied properties.
5. Finish with modern features like `init` and `required`.
6. Use the mini-project and challenge project to combine ideas.

## Notes About the Folder

- `.dotnet` and `.templateengine` were created by the local .NET CLI during project generation.
- They are not sample projects and can be ignored during teaching.
