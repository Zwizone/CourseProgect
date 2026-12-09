using HabitTracker.Models;

namespace HabitTracker.Services;

public static class SessionManager
{
    public static User? CurrentUser { get; private set; }

    public static bool IsGuest => CurrentUser?.Role?.Name == "Guest";

    public static bool IsAdmin => CurrentUser?.Role?.Name == "Admin";

    public static void Login(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        CurrentUser = user;
    }

    public static void Logout()
    {
        CurrentUser = null;
    }
}
