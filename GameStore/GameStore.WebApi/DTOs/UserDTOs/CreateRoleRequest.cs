namespace GameStore.WebApi.DTOs.UserDTOs;

public class CreateRoleRequest
{
    public NewRoleDto Role { get; set; } = default!;

    public List<string> Permissions { get; set; } =
        [];
}