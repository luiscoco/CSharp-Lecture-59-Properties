Car car = new Car
{
    // Brand and Model are simple auto-implemented properties.
    Brand = "Toyota",
    Model = "Corolla",

    // Year and Mileage are validated properties.
    Year = 2022,
    Mileage = 42000
};

Console.WriteLine("Initial Car Details");
PrintCar(car);
Console.WriteLine();

Console.WriteLine("Trying invalid values...");
car.Year = 1890;
car.Mileage = -50;
Console.WriteLine();

Console.WriteLine("Final Car Details");
PrintCar(car);

void PrintCar(Car value)
{
    Console.WriteLine($"Brand: {value.Brand}");
    Console.WriteLine($"Model: {value.Model}");
    Console.WriteLine($"Year: {value.Year}");
    Console.WriteLine($"Mileage: {value.Mileage}");
    Console.WriteLine($"Category: {value.Category}");
}

class Car
{
    private int _year;
    private int _mileage;

    // Simple properties store basic values with no special rules.
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;

    // Validated properties check incoming data before storing it.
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

    public int Mileage
    {
        get
        {
            return _mileage;
        }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Invalid mileage. Mileage cannot be negative.");
                return;
            }

            _mileage = value;
        }
    }

    // A computed property returns a value based on other properties.
    public string Category =>
        Mileage < 1000 ? "New" :
        Mileage <= 100000 ? "Used" :
        "High Mileage";
}
