namespace GameStore.WebApi.DTOs.UserDTOs;

public class LoginRequest
{
    public string Login { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public bool InternalAuth { get; set; } = true;
}
