namespace GameStore.WebApi.DTOs.UserDTOs;

public class PageAccessRequest
{
    public string TargetPage { get; set; } = string.Empty;

    public string? TargetId { get; set; }
}