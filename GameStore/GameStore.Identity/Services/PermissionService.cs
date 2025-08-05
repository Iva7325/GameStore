using GameStore.Identity.Models;

namespace GameStore.Identity.Services;
public static class PermissionService
{
    public static List<string> GetAllPermissions()
    {
        return
            [.. Enum.GetNames(typeof(Permissions))];
    }
}