namespace GameStore.WebApi.DTOs.UserDTOs;

public class CreateUserRequest
{
    public UserDto User { get; set; } = default!;

    public List<string> Roles { get; set; } =
        [];

    public string Password { get; set; } = string.Empty;
}
