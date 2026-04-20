Customer customer = new Customer
{
    FirstName = "Ava",
    LastName = "Martinez",
    Phone = "555-0199"
};

Console.WriteLine("Customer Details");
Console.WriteLine($"First Name: {customer.FirstName}");
Console.WriteLine($"Last Name: {customer.LastName}");
Console.WriteLine($"Phone: {customer.Phone}");

class Customer
{
    // required means these properties must be assigned when the object is created.
    // This helps avoid partially initialized objects.
    // It improves safety because the compiler checks object creation for us.
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? Phone { get; set; }
}
