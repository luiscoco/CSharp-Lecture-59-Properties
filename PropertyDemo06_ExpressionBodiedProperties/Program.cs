Temperature temperature = new Temperature
{
    Celsius = 25
};

Console.WriteLine("Temperature Values");
Console.WriteLine($"Celsius: {temperature.Celsius:F1} C");
Console.WriteLine($"Fahrenheit: {temperature.Fahrenheit:F1} F");
Console.WriteLine($"Kelvin: {temperature.Kelvin:F2} K");

class Temperature
{
    public double Celsius { get; set; }

    // Expression-bodied properties are useful for short calculations
    // that can be written clearly in a single line.
    public double Fahrenheit => (Celsius * 9 / 5) + 32;
    public double Kelvin => Celsius + 273.15;
}
