using System.Security.Claims;

namespace GameStore.Identity.Services;
public static class RoleHierarchy
{
    private static readonly List<string> Hierarchy =
    [
        "Guest",
        "User",
        "Moderator",
        "Manager",
        "Admin",
    ];

    public static bool HasRoleOrHigher(ClaimsPrincipal user, string requiredRole)
    {
        var userRoles = user.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

        var requiredIndex = Hierarchy.IndexOf(requiredRole);

        return userRoles.Any(userRole =>
            Hierarchy.IndexOf(userRole) >= requiredIndex);
    }
}
