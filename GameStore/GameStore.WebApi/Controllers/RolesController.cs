using System.Security.Claims;
using GameStore.Identity.Services;
using GameStore.WebApi.DTOs.UserDTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameStore.WebApi.Controllers;
[Route("[controller]")]
[ApiController]
public class RolesController(RoleManager<IdentityRole> roleManager) : ControllerBase
{
    private readonly RoleManager<IdentityRole> _roleManager = roleManager;

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<RoleDto>))]
    public async Task<IActionResult> GetAllRolesAsync()
    {
        var roles = await _roleManager.Roles
            .Select(r => new RoleDto
            {
                Id = r.Id,
                Name = r.Name ?? string.Empty,
            })
            .ToListAsync();

        return Ok(roles);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(RoleDto))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRoleByIdAsync(string id)
    {
        var roleDto = await _roleManager.Roles
            .Where(r => r.Id == id)
            .Select(r => new RoleDto
            {
                Id = r.Id,
                Name = r.Name ?? string.Empty,
            })
            .FirstOrDefaultAsync();

        return roleDto is null ? NotFound() : Ok(roleDto);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(IEnumerable<IdentityError>))]
    public async Task<IActionResult> DeleteRoleAsync(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role is null)
        {
            return NotFound();
        }

        var result = await _roleManager.DeleteAsync(role);

        return !result.Succeeded ? BadRequest(result.Errors) : NoContent();
    }

    [HttpGet("permissions")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<string>))]
    public IActionResult GetPermissions()
    {
        var permissions = PermissionService.GetAllPermissions();
        return Ok(permissions);
    }

    [HttpGet("{id}/permissions")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<string>))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRolePermissionsAsync(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role is null)
        {
            return NotFound();
        }

        var claims = await _roleManager.GetClaimsAsync(role);

        var permissions = claims
            .Where(c => c.Type == "permission")
            .Select(c => c.Value)
            .ToList();

        return Ok(permissions);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(RoleDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(IEnumerable<IdentityError>))]
    public async Task<IActionResult> CreateRoleAsync([FromBody] CreateRoleRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Role.Name))
        {
            return BadRequest("Role name cannot be empty.");
        }

        var role = new IdentityRole
        {
            Name = request.Role.Name,
            NormalizedName = request.Role.Name.ToUpperInvariant(),
        };

        var result = await _roleManager.CreateAsync(role);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        if (request.Permissions is not null && request.Permissions.Count != 0)
        {
            foreach (var permission in request.Permissions.Distinct())
            {
                await _roleManager.AddClaimAsync(role, new Claim("permission", permission));
            }
        }

        var roleDto = new RoleDto
        {
            Id = role.Id,
            Name = role.Name ?? string.Empty,
        };

        return CreatedAtAction("GetRoleById", new { id = role.Id }, roleDto);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateRoleAsync([FromBody] UpdateRoleRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Role.Id) || string.IsNullOrWhiteSpace(request.Role.Name))
        {
            return BadRequest("Role ID and name cannot be empty.");
        }

        var role = await _roleManager.FindByIdAsync(request.Role.Id);
        if (role is null)
        {
            return NotFound();
        }

        role.Name = request.Role.Name;
        role.NormalizedName = request.Role.Name.ToUpperInvariant();
        var result = await _roleManager.UpdateAsync(role);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        // Clear existing permissions
        var existingClaims = await _roleManager.GetClaimsAsync(role);
        foreach (var claim in existingClaims.Where(c => c.Type == "permission").ToList())
        {
            await _roleManager.RemoveClaimAsync(role, claim);
        }

        // Add new permissions
        if (request.Permissions is not null && request.Permissions.Count != 0)
        {
            foreach (var permission in request.Permissions.Distinct())
            {
                await _roleManager.AddClaimAsync(role, new Claim("permission", permission));
            }
        }

        var roleDto = new RoleDto
        {
            Id = role.Id,
            Name = role.Name ?? string.Empty,
        };
        return Ok(roleDto);
    }
}
