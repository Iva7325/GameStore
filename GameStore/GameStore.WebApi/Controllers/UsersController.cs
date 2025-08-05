using System.Globalization;
using System.Security.Claims;
using GameStore.Data.AzureBlob.NotificationService;
using GameStore.Identity.Services;
using GameStore.WebApi.DTOs.Notifications;
using GameStore.WebApi.DTOs.UserDTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameStore.WebApi.Controllers;
[Route("[controller]")]
[ApiController]
public class UsersController(SignInManager<IdentityUser> signInManager,
    UserManager<IdentityUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IAuthService authService) : ControllerBase
{
    private readonly SignInManager<IdentityUser> _signInManager = signInManager;
    private readonly UserManager<IdentityUser> _userManager = userManager;
    private readonly RoleManager<IdentityRole> _roleManager = roleManager;
    private readonly IAuthService _authService = authService;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestWrapper request)
    {
        var model = request.Model;
        var user = await _userManager.FindByNameAsync(model.Login);
        if (user is null)
        {
            return Unauthorized("Invalid login attempt");
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
        if (!result.Succeeded)
        {
            return Unauthorized("Invalid credentials");
        }

        var token = _authService.GenerateTokenString(user);
        return Ok(new LoginResponse { Token = token });
    }

    [HttpPost("access")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(object))]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CheckAccess([FromBody] PageAccessRequest request)
    {
        var userPrincipal = HttpContext.User;
        var requiredPermission = request.TargetPage;

        // Step 1: Validate requested permission against known permissions
        var allPermissions = PermissionService.GetAllPermissions();

        if (!allPermissions.Contains(requiredPermission, StringComparer.OrdinalIgnoreCase))
        {
            // If not found in enum, allow as Guest access
            return Ok(new { access = true });
        }

        // Step 2: Get roles for authenticated user or fallback to Guest
        List<string> userRoles =
            [];

        if (userPrincipal.Identity?.IsAuthenticated == true)
        {
            var user = await _userManager.GetUserAsync(userPrincipal);
            if (user is not null)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userRoles.AddRange(roles);
            }
        }

        if (userRoles.Count == 0)
        {
            userRoles.Add("Guest");
        }

        // Step 3: Load all permission claims for user's roles
        var rolesWithClaims = await _roleManager.Roles
            .Where(r => userRoles.Contains(r.Name!))
            .ToListAsync();

        foreach (var role in rolesWithClaims)
        {
            var claims = await _roleManager.GetClaimsAsync(role);
            if (claims.Any(c => c.Type == "permission" && c.Value.Equals(requiredPermission, StringComparison.OrdinalIgnoreCase)))
            {
                return Ok(new { access = true });
            }
        }

        return Forbid("You do not have permission to access this page.");
    }

    [HttpGet]
    public async Task<IActionResult> GetAllUsersAsync()
    {
        var users = _userManager.Users
            .Select(u => new UserSummaryDto
            {
                Id = u.Id,
                Name = u.UserName ?? "Unnamed",
            });

        return Ok(await users.ToListAsync());
    }

    [HttpGet("{id}", Name = "GetUserById")]
    public async Task<IActionResult> GetUserByIdAsync(string id)
    {
        var userDto = await _userManager.Users
            .Where(u => u.Id == id)
            .Select(u => new UserSummaryDto
            {
                Id = u.Id,
                Name = u.UserName ?? "Unnamed",
            })
            .FirstOrDefaultAsync();

        return userDto is not null ? Ok(userDto) : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUserAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user is null)
        {
            return NotFound();
        }

        var result = await _userManager.DeleteAsync(user);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        return NoContent(); // 204
    }

    [HttpPost]
    public async Task<IActionResult> CreateUserAsync([FromBody] CreateUserRequest request)
    {
        var user = new IdentityUser
        {
            UserName = request.User.Name,
            Email = request.User.Name,
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        var roleNames = await _roleManager.Roles
            .Where(r => request.Roles.Contains(r.Id))
            .Select(r => r.Name!)
            .ToListAsync();

        await _userManager.AddToRolesAsync(user, roleNames);

        return !result.Succeeded
            ? BadRequest(result.Errors)
            : CreatedAtAction("GetUserById", new { id = user.Id }, new UserSummaryDto
            {
                Id = user.Id,
                Name = user.UserName ?? "Unnamed",
            });
    }

    [HttpPut]
    public async Task<IActionResult> UpdateUserAsync([FromBody] UpdateUserRequest request)
    {
        var user = await _userManager.FindByIdAsync(request.User.Id);
        if (user is null)
        {
            return NotFound();
        }

        user.UserName = request.User.Name;
        user.Email = request.User.Name;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        // Remove existing roles
        var existingRoles = await _userManager.GetRolesAsync(user);
        if (existingRoles.Any())
        {
            await _userManager.RemoveFromRolesAsync(user, existingRoles);
        }

        var roleNames = await _roleManager.Roles
            .Where(r => request.Roles.Contains(r.Id))
            .Select(r => r.Name!)
            .ToListAsync();
        await _userManager.AddToRolesAsync(user, roleNames);

        return Ok(new UserSummaryDto
        {
            Id = user.Id,
            Name = user.UserName ?? "Unnamed",
        });
    }

    [HttpGet("{id}/roles")]
    public async Task<IActionResult> GetUserRolesAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        var roleNames = await _userManager.GetRolesAsync(user);

        var roleEntities = await _roleManager.Roles
            .Where(r => roleNames.Contains(r.Name!))
            .ToListAsync();

        return Ok(roleEntities.Select(role => new RoleDto
        {
            Id = role.Id,
            Name = role.Name!,
        }).ToList());
    }

    [HttpGet("my/notifications")]
    public async Task<IActionResult> GetUserNotificationsAsync()
    {
        var user = await _userManager.GetUserAsync(HttpContext.User);
        if (user is null)
        {
            return Ok(new List<string> { NotificationMethod.Push.ToString().ToLower(CultureInfo.CurrentCulture) });
        }

        var claims = await _userManager.GetClaimsAsync(user);

        var notificationMethods = claims
            .Where(c => c.Type == "notification")
            .Select(c => c.Value)
            .ToList();

        return Ok(notificationMethods);
    }

    [HttpPut("notifications")]
    public async Task<IActionResult> UpdateUserNotificationsAsync([FromBody] UpdateUserNotificationRequest notifications)
    {
        var user = await _userManager.GetUserAsync(HttpContext.User);
        if (user is null)
        {
            return NoContent(); // No user logged in, no notifications to update
        }

        var existingClaims = await _userManager.GetClaimsAsync(user);
        var existingNotificationClaims = existingClaims
            .Where(c => c.Type == "notification")
            .ToList();

        // Remove existing notification claims
        if (existingNotificationClaims.Count != 0)
        {
            await _userManager.RemoveClaimsAsync(user, existingNotificationClaims);
        }

        // Add new notification claims
        var newClaims = notifications.Notifications
            .Select(method => new Claim("notification", method))
            .ToList();

        if (newClaims.Count != 0)
        {
            await _userManager.AddClaimsAsync(user, newClaims);
        }

        return NoContent();
    }
}
