using GameStore.Identity.Models;
using Microsoft.AspNetCore.Identity;

namespace GameStore.Identity.Services;
public interface IAuthService
{
    string GenerateTokenString(IdentityUser user);

    Task<bool> Login(LoginModel model);

    Task<IdentityResult> RegisterUser(RegisterModel model);
}
