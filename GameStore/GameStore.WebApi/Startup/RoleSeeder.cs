using Microsoft.AspNetCore.Identity;

namespace GameStore.WebApi.Startup;

public static class RoleSeeder
{
    public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        var roles = new[]
        {
                new IdentityRole("Guest") { NormalizedName = "GUEST" },
                new IdentityRole("User") { NormalizedName = "USER" },
                new IdentityRole("Moderator") { NormalizedName = "MODERATOR" },
                new IdentityRole("Manager") { NormalizedName = "MANAGER" },
                new IdentityRole("Administrator") { NormalizedName = "ADMINISTRATOR" },
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role.Name!))
            {
                await roleManager.CreateAsync(role);
            }
        }
    }
}
