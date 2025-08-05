using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GameStore.Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace GameStore.Identity.Services;
public class AuthService(UserManager<IdentityUser> userManager, IConfiguration configuration) : IAuthService
{
    private readonly UserManager<IdentityUser> _userManager = userManager;
    private readonly IConfiguration _config = configuration;

    public string GenerateTokenString(IdentityUser user)
    {
        List<Claim> claims =
            [
                new(ClaimTypes.Email, user.Email!),
                new(ClaimTypes.Name, user.Email!),
                new(ClaimTypes.NameIdentifier, user.Id),
            ];

        var roles = _userManager.GetRolesAsync(user);

        foreach (var role in roles.Result)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

        var signinCred = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha512Signature);

        var securityToken = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.Now.AddHours(1),
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            signingCredentials: signinCred);

        var tokenString = new JwtSecurityTokenHandler().WriteToken(securityToken);
        return tokenString;
    }

    public async Task<bool> Login(LoginModel model)
    {
        var identityUser = await _userManager.FindByEmailAsync(model.Email);
        if (identityUser is null)
        {
            return false;
        }

        var result = await _userManager.CheckPasswordAsync(identityUser, model.Password);
        return result;
    }

    public async Task<IdentityResult> RegisterUser(RegisterModel model)
    {
        var identityUser = new IdentityUser
        {
            UserName = model.Email,
            Email = model.Email,
        };
        var result = await _userManager.CreateAsync(identityUser, model.Password);

        return result;
    }
}