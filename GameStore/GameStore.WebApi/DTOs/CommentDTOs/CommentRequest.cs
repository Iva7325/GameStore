namespace GameStore.WebApi.DTOs.CommentDTOs;

public class CommentRequest
{
    public CommentDto Comment { get; set; }

    public string? ParentId { get; set; }

    public string? Action { get; set; } // "quote" or "reply" or null
}
