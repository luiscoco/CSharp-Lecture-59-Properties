UserProfile profile = new UserProfile
{
    UserName = "luis_dev",
    Email = "luis@example.com",
    CreatedAt = new DateTime(2026, 4, 20, 10, 30, 0)
};

Console.WriteLine("User Profile");
Console.WriteLine($"User Name: {profile.UserName}");
Console.WriteLine($"Email: {profile.Email}");
Console.WriteLine($"Created At: {profile.CreatedAt}");

class UserProfile
{
    // Init-only properties can be assigned only during object creation.
    // A property with set can also be changed later after the object exists.
    public string UserName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}
