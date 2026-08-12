using SupportTicketSystem.BL.DTOs.TimeEntries;
using SupportTicketSystem.BL.Interfaces;
using SupportTicketSystem.BL.Mapping;
using SupportTicketSystem.BL.Rules;
using SupportTicketSystem.Common.Enums;
using SupportTicketSystem.Common.Exceptions;
using SupportTicketSystem.DAL.Entities;
using SupportTicketSystem.DAL.Interfaces;

namespace SupportTicketSystem.BL.Services;

public class TimeEntryService : ITimeEntryService
{
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _currentUser;

    public TimeEntryService(IUnitOfWork uow, ICurrentUserService currentUser)
    {
        _uow = uow;
        _currentUser = currentUser;
    }

    public async Task<TimeEntryDto> AddAsync(int ticketId, CreateTimeEntryRequestDto request, CancellationToken ct = default)
    {
        if (_currentUser.Role is not (UserRole.Admin or UserRole.SupportAgent))
        {
            throw new ForbiddenException("Only a Support Agent or Admin may log time against a ticket.");
        }

        var ticket = await _uow.Tickets.GetByIdAsync(ticketId, ct)
            ?? throw new NotFoundException(nameof(Ticket), ticketId);

        if (!TicketAccessPolicy.CanAccess(_currentUser.Role, _currentUser.UserId, ticket))
        {
            throw new NotFoundException(nameof(Ticket), ticketId);
        }

        if (request.DurationMinutes <= 0 || request.DurationMinutes > 24 * 60)
        {
            throw new BusinessRuleException("DurationMinutes must be between 1 and 1440 (24 hours).");
        }

        if (request.WorkDate > DateOnly.FromDateTime(DateTime.UtcNow))
        {
            throw new BusinessRuleException("WorkDate cannot be in the future.");
        }

        var now = DateTime.UtcNow;
        var entry = new TimeEntry
        {
            TicketId = ticketId,
            AgentUserId = _currentUser.UserId,
            WorkDate = request.WorkDate,
            DurationMinutes = request.DurationMinutes,
            Description = request.Description?.Trim(),
            CreatedAtUtc = now
        };

        await _uow.TimeEntries.AddAsync(entry, ct);

        ticket.UpdatedAtUtc = now;
        _uow.Tickets.Update(ticket);

        await _uow.TicketActivities.AddAsync(new TicketActivity
        {
            TicketId = ticketId,
            ActorUserId = _currentUser.UserId,
            ActivityType = ActivityType.TimeLogged,
            OldValue = null,
            NewValue = $"{request.DurationMinutes} min logged",
            CreatedAtUtc = now
        }, ct);

        await _uow.SaveChangesAsync(ct);

        var agent = await _uow.Users.GetByIdAsync(_currentUser.UserId, ct);
        entry.AgentUser = agent!;

        return entry.ToDto();
    }
}
