namespace GameStore.Identity.Services;
public static class EndPointsAccessLevels
{
    private static readonly Dictionary<string, string> _endPointsAccessLevels = new()
    {
        { "Games", "Guest" },
        { "Genres", "Manager" },
        { "Platforms", "Manager" },
        { "Publishers", "Manager" },
        { "History", "Manager" },
        { "Users", "Admin" },
        { "Roles", "Admin" },
        { "Orders", "Manager" },
        { "Payments", "Manager" },
        { "Comments", "User" },
        { "Ban", "Moderator" },
        { "Auth", "Guest" },
        { "AddGame", "Manager" },
        { "UpdateGame", "Manager" },
        { "DeleteGame", "Manager" },
    };

    public static string GetAccessLevel(string endPoint)
    {
        return _endPointsAccessLevels.TryGetValue(endPoint, out var accessLevel) ? accessLevel : "Guest";
    }
}
