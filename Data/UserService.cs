namespace EventEase.Data;

// Session state for the person using the app right now.
// Registered as scoped, so it lives for the whole Blazor circuit
// and remembers the user between page changes.
public class UserService
{
    public bool IsLoggedIn { get; private set; }

    public string UserName { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public void Login(string name, string email)
    {
        UserName = name;
        Email = email;
        IsLoggedIn = true;
    }

    public void Logout()
    {
        UserName = string.Empty;
        Email = string.Empty;
        IsLoggedIn = false;
    }
}
