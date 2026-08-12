using SupportTicketSystem.BL.DTOs.Comments;

namespace SupportTicketSystem.BL.Interfaces;

public interface ICommentService
{
    Task<CommentDto> AddAsync(int ticketId, CreateCommentRequestDto request, CancellationToken ct = default);
}
