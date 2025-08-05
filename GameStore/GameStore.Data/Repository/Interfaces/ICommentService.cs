using GameStore.Data.Entities;

namespace GameStore.Data.Repository.Interfaces;
public interface ICommentService
{
    Task<Comment> CreateNewCommentAsync(Comment comment, CancellationToken token = default);

    Task<Comment> GetCommentByIdAsync(Guid id, CancellationToken token = default);

    Task DeleteCommentOrQuoteAsync(Guid gameId, Guid commentId, CancellationToken token = default);
}
