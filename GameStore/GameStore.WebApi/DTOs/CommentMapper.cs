using System.Globalization;
using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.CommentDTOs;
using GameStore.WebApi.DTOs.Interfaces;

namespace GameStore.WebApi.DTOs;

public class CommentMapper() : ICommentMapper
{
    public Comment MapRequestToComment(Game game, CommentRequest request)
    {
        var body = request.Comment.Body.Trim();

        if (Guid.TryParse(request.ParentId, out Guid parentIdGuid))
        {
            var parent = game.Comments.FirstOrDefault(c => c.Id == parentIdGuid)
                ?? throw new ArgumentException($"Parent comment with ID {parentIdGuid} not found in game comments.");
            if (string.Equals(request.Action?.ToLower(CultureInfo.CurrentCulture), "reply"))
            {
                body = $"[{parent.Name}], {body}";
            }
            else if (string.Equals(request.Action?.ToLower(CultureInfo.CurrentCulture), "quote"))
            {
                body = $"[{parent.Body}], {body}";
            }
        }

        var newComment = new Comment
        {
            Name = request.Comment.Id.Trim(),
            Body = body,
            GameId = game.Id,
            ParentCommentId = parentIdGuid == Guid.Empty ? null : parentIdGuid,
        };

        return newComment;
    }
}
