using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.CommentDTOs;

namespace GameStore.WebApi.DTOs.Interfaces;

public interface ICommentMapper
{
    Comment MapRequestToComment(Game game, CommentRequest request);
}
