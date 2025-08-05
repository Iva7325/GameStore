namespace GameStore.WebApi.DTOs.UserDTOs;

public class UpdateUserRequest
{
    public UserUpdateDto User { get; set; } = default!;

    public List<string> Roles { get; set; } =
        [];

    public string Password { get; set; } = string.Empty;
}
