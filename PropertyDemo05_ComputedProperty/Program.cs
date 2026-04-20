Rectangle rectangle = new Rectangle
{
    Width = 5.5,
    Height = 3.0
};

Console.WriteLine("Rectangle Details");
Console.WriteLine($"Width: {rectangle.Width}");
Console.WriteLine($"Height: {rectangle.Height}");
Console.WriteLine($"Area: {rectangle.Area}");

class Rectangle
{
    public double Width { get; set; }
    public double Height { get; set; }

    // A computed property calculates its value from other properties.
    // It should not usually store duplicate data that can be derived.
    // Area is better calculated from Width and Height than assigned manually.
    public double Area => Width * Height;
}
