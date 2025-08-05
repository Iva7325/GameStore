using GameStore.Data.Entities;
using GameStore.Data.Helper;
using GameStore.Data.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GameStore.Data.Repository;
public class CommentService(GameStoreDbContext context, ILogger<CommentService> logger) : ICommentService
{
    private readonly GameStoreDbContext _context = context;
    private readonly ILogger<CommentService> _logger = logger;

    public async Task<Comment> CreateNewCommentAsync(Comment comment, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(CreateNewCommentAsync)} started");

        comment.Id = Guid.NewGuid();
        var newComment = await _context.Comments.AddAsync(comment, token);

        await _context.SaveChangesAsync(token);

        _logger.LogServiceInfo($"{nameof(CreateNewCommentAsync)} completed, Created game with ID {newComment.Entity.Id}");

        return newComment.Entity;
    }

    public async Task<Comment> GetCommentByIdAsync(Guid id, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetCommentByIdAsync)} started for ID {id}");
        var comment = await _context.Comments.FindAsync([id], token);

        _logger.LogServiceInfo($"{nameof(GetCommentByIdAsync)} completed for ID {id}");
        return comment;
    }

    public async Task DeleteCommentOrQuoteAsync(Guid gameId, Guid commentId, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(DeleteCommentOrQuoteAsync)} started for Game ID {gameId} and Comment ID {commentId}");

        var comment = await _context.Comments
            .FirstOrDefaultAsync(c => c.Id == commentId && c.GameId == gameId, token);

        if (comment is null)
        {
            _logger.LogServiceWarning($"Comment with ID {commentId} not found for Game ID {gameId}");
            return;
        }

        // Soft-delete: Replace body
        const string deletedMessage = "A comment/quote was deleted";

        // Also replace body in any child quotes that include original body text
        var quotedComments = await _context.Comments
            .Where(c => c.GameId == gameId &&
                (c.Body.StartsWith($"[{comment.Body}],") || c.Body.Contains($"[{comment.Body}],")))
            .ToListAsync(token);

        foreach (var quoted in quotedComments)
        {
            quoted.Body = deletedMessage;
        }

        comment.Body = deletedMessage;

        await _context.SaveChangesAsync(token);
        _logger.LogServiceInfo($"{nameof(DeleteCommentOrQuoteAsync)} completed for Game ID {gameId} and Comment ID {commentId}");
    }
}
