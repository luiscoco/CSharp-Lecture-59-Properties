BankAccount account = new BankAccount();

Console.WriteLine("Step 1: Set a valid balance of 1500.00");
account.Balance = 1500.00m;
Console.WriteLine($"Current balance: {account.Balance:C}");
Console.WriteLine();

Console.WriteLine("Step 2: Try to set an invalid balance of -200.00");
account.Balance = -200.00m;
Console.WriteLine($"Current balance: {account.Balance:C}");
Console.WriteLine();

Console.WriteLine($"Final balance: {account.Balance:C}");

class BankAccount
{
    // A backing field is the private variable that actually stores the value.
    private decimal _balance;

    // A full property is useful when we need logic in get or set.
    public decimal Balance
    {
        get
        {
            return _balance;
        }
        set
        {
            // Validation inside the setter helps stop invalid data
            // from being stored in the object.
            if (value < 0)
            {
                Console.WriteLine("Invalid balance. Balance cannot be negative.");
                return;
            }

            _balance = value;
        }
    }
}
