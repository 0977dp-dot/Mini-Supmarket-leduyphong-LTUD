namespace MiniSupermarket.WinForms;

internal static class SessionManager
{
    public static string JwtToken { get; set; } = string.Empty;
    public static string CurrentUsername { get; set; } = string.Empty;
    public static string CurrentRole { get; set; } = string.Empty;
    public static bool IsAdmin => CurrentRole == "Admin";

    public static void Clear()
    {
        JwtToken = string.Empty;
        CurrentUsername = string.Empty;
        CurrentRole = string.Empty;
    }
}
