Door door = new Door();

Console.WriteLine($"Initial state: {(door.IsOpen ? "Open" : "Closed")}");

door.Open();
Console.WriteLine($"After Open(): {(door.IsOpen ? "Open" : "Closed")}");

door.Close();
Console.WriteLine($"After Close(): {(door.IsOpen ? "Open" : "Closed")}");

class Door
{
    // IsOpen should not be set freely from outside the class.
    // The private setter keeps control inside the object.
    public bool IsOpen { get; private set; }

    // Methods like Open and Close describe real business actions
    // more clearly than arbitrary property assignment.
    public void Open()
    {
        IsOpen = true;
    }

    public void Close()
    {
        IsOpen = false;
    }
}
