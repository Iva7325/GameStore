namespace GameStore.WebApi.DTOs.CommentDTOs;

public class CommentResponseDtoWithId
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public string Body { get; set; }

    public List<CommentResponseDtoWithId> ChildComments { get; set; } =
        [];
}
