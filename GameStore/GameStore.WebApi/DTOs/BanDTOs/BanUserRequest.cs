namespace GameStore.WebApi.DTOs.BanDTOs;

public class BanUserRequest
{
    public string User { get; set; } = string.Empty;

    public string Duration { get; set; } = string.Empty;
}