namespace GameStore.WebApi.DTOs.UserDTOs;

public class UpdateRoleRequest
{
    public RoleUpdateDto Role { get; set; } = default!;

    public List<string> Permissions { get; set; } =
        [];
}