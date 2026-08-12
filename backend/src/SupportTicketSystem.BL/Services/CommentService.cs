using SupportTicketSystem.BL.DTOs.Comments;
using SupportTicketSystem.BL.Interfaces;
using SupportTicketSystem.BL.Mapping;
using SupportTicketSystem.BL.Rules;
using SupportTicketSystem.Common.Exceptions;
using SupportTicketSystem.DAL.Entities;
using SupportTicketSystem.DAL.Interfaces;

namespace SupportTicketSystem.BL.Services;

public class CommentService : ICommentService
{
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _currentUser;

    public CommentService(IUnitOfWork uow, ICurrentUserService currentUser)
    {
        _uow = uow;
        _currentUser = currentUser;
    }

    public async Task<CommentDto> AddAsync(int ticketId, CreateCommentRequestDto request, CancellationToken ct = default)
    {
        var ticket = await _uow.Tickets.GetByIdAsync(ticketId, ct)
            ?? throw new NotFoundException(nameof(Ticket), ticketId);

        if (!TicketAccessPolicy.CanAccess(_currentUser.Role, _currentUser.UserId, ticket))
        {
            throw new NotFoundException(nameof(Ticket), ticketId);
        }

        if (string.IsNullOrWhiteSpace(request.Content))
        {
            throw new BusinessRuleException("Comment content cannot be empty.");
        }

        var now = DateTime.UtcNow;
        var comment = new Comment
        {
            TicketId = ticketId,
            AuthorUserId = _currentUser.UserId,
            Content = request.Content.Trim(),
            CreatedAtUtc = now
        };

        await _uow.Comments.AddAsync(comment, ct);

        ticket.UpdatedAtUtc = now;
        _uow.Tickets.Update(ticket);

        await _uow.SaveChangesAsync(ct);

        var author = await _uow.Users.GetByIdAsync(_currentUser.UserId, ct);
        comment.AuthorUser = author!;

        return comment.ToDto();
    }
}
