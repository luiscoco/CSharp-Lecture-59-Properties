Product product = new Product();

Console.WriteLine("Assigning valid values...");
product.Name = "Notebook";
product.Price = 12.50m;
product.Stock = 30;
Console.WriteLine();

Console.WriteLine("Trying invalid values...");
product.Price = -5.00m;
product.Stock = -10;
Console.WriteLine();

Console.WriteLine("Final Product State");
Console.WriteLine($"Name: {product.Name}");
Console.WriteLine($"Price: {product.Price:C}");
Console.WriteLine($"Stock: {product.Stock}");
Console.WriteLine();
Console.WriteLine("Summary: property validation helped keep the product object consistent.");

class Product
{
    private decimal _price;
    private int _stock;

    public string Name { get; set; } = string.Empty;

    // Validation in properties helps keep objects consistent by preventing
    // invalid values from replacing valid data.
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

    public int Stock
    {
        get
        {
            return _stock;
        }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Warning: Stock cannot be less than 0. The old value was kept.");
                return;
            }

            _stock = value;
        }
    }
}
