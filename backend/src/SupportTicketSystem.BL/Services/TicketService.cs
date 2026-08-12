using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.BL.DTOs;
using SupportTicketSystem.BL.DTOs.Tickets;
using SupportTicketSystem.BL.Interfaces;
using SupportTicketSystem.BL.Mapping;
using SupportTicketSystem.BL.Rules;
using SupportTicketSystem.Common.Constants;
using SupportTicketSystem.Common.Enums;
using SupportTicketSystem.Common.Exceptions;
using SupportTicketSystem.DAL.Entities;
using SupportTicketSystem.DAL.Interfaces;

namespace SupportTicketSystem.BL.Services;

public class TicketService : ITicketService
{
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _currentUser;

    public TicketService(IUnitOfWork uow, ICurrentUserService currentUser)
    {
        _uow = uow;
        _currentUser = currentUser;
    }

    public async Task<PagedResultDto<TicketListItemDto>> SearchAsync(TicketQueryDto query, CancellationToken ct = default)
    {
        var parameters = new TicketQueryParameters
        {
            SearchTerm = query.SearchTerm,
            SortBy = query.SortBy,
            SortDescending = query.SortDescending,
            PageNumber = query.PageNumber <= 0 ? PaginationDefaults.DefaultPageNumber : query.PageNumber,
            PageSize = query.PageSize <= 0 || query.PageSize > PaginationDefaults.MaxPageSize
                ? PaginationDefaults.DefaultPageSize
                : query.PageSize
        };

        if (!string.IsNullOrWhiteSpace(query.Status) && Enum.TryParse<TicketStatus>(query.Status, true, out var status))
            parameters.Status = status;

        if (!string.IsNullOrWhiteSpace(query.Priority) && Enum.TryParse<TicketPriority>(query.Priority, true, out var priority))
            parameters.Priority = priority;

        switch (_currentUser.Role)
        {
            case UserRole.Customer:
                parameters.CreatedByUserId = _currentUser.UserId;
                break;
            case UserRole.SupportAgent:
                parameters.AssignedAgentId = _currentUser.UserId;
                break;
            case UserRole.Admin:
                break; 
        }

        var result = await _uow.Tickets.SearchAsync(parameters, ct);

        return new PagedResultDto<TicketListItemDto>
        {
            Items = result.Items.Select(t => t.ToListItemDto()).ToList(),
            TotalCount = result.TotalCount,
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalPages = result.TotalPages
        };
    }

    public async Task<TicketDetailDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var ticket = await _uow.Tickets.GetByIdWithDetailsAsync(id, ct)
            ?? throw new NotFoundException(nameof(Ticket), id);

        EnsureCallerCanAccess(ticket);

        return BuildDetailDto(ticket);
    }

    public async Task<TicketDetailDto> CreateAsync(CreateTicketRequestDto request, CancellationToken ct = default)
    {
        if (_currentUser.Role != UserRole.Customer)
        {
            throw new ForbiddenException("Only a Customer may create a new ticket.");
        }

        if (!Enum.TryParse<TicketPriority>(request.Priority, true, out var priority))
        {
            priority = TicketPriority.Medium;
        }

        var now = DateTime.UtcNow;
        var ticket = new Ticket
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Status = TicketStatus.Open,
            Priority = priority,
            CreatedByUserId = _currentUser.UserId, 
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        await _uow.Tickets.AddAsync(ticket, ct);
        await _uow.SaveChangesAsync(ct);

        await _uow.TicketActivities.AddAsync(new TicketActivity
        {
            TicketId = ticket.Id,
            ActorUserId = _currentUser.UserId,
            ActivityType = ActivityType.Created,
            OldValue = null,
            NewValue = "Ticket created",
            CreatedAtUtc = now
        }, ct);
        await _uow.SaveChangesAsync(ct);

        return await GetByIdAsync(ticket.Id, ct);
    }

    public async Task<TicketDetailDto> UpdateStatusAsync(int id, UpdateTicketStatusRequestDto request, CancellationToken ct = default)
    {
        var ticket = await _uow.Tickets.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Ticket), id);

        EnsureCallerCanAccess(ticket);

        if (!Enum.TryParse<TicketStatus>(request.Status, true, out var newStatus))
        {
            throw new BusinessRuleException($"'{request.Status}' is not a valid ticket status.");
        }

        var oldStatus = ticket.Status;

        if (!TicketStatusTransitionRules.IsAllowedForRole(_currentUser.Role, oldStatus, newStatus))
        {
            throw new BusinessRuleException(
                $"Transitioning a ticket from '{oldStatus}' to '{newStatus}' is not allowed for role '{_currentUser.Role}'.");
        }

        ApplyRowVersionCheck(ticket, request.RowVersion);

        var now = DateTime.UtcNow;
        ticket.Status = newStatus;
        ticket.UpdatedAtUtc = now;
        if (newStatus == TicketStatus.Resolved) ticket.ResolvedAtUtc = now;
        if (newStatus == TicketStatus.Closed) ticket.ClosedAtUtc = now;
        if (newStatus is TicketStatus.Open or TicketStatus.InProgress)
        {
            ticket.ResolvedAtUtc = null;
            ticket.ClosedAtUtc = null;
        }

        _uow.Tickets.Update(ticket);

        await _uow.TicketActivities.AddAsync(new TicketActivity
        {
            TicketId = ticket.Id,
            ActorUserId = _currentUser.UserId,
            ActivityType = ActivityType.StatusChanged,
            OldValue = oldStatus.ToString(),
            NewValue = newStatus.ToString(),
            CreatedAtUtc = now
        }, ct);

        await SaveWithConcurrencyHandlingAsync(ct);

        return await GetByIdAsync(id, ct);
    }

    public async Task<TicketDetailDto> UpdatePriorityAsync(int id, UpdateTicketPriorityRequestDto request, CancellationToken ct = default)
    {
        if (_currentUser.Role != UserRole.Admin)
        {
            throw new ForbiddenException("Only an Admin may change ticket priority.");
        }

        var ticket = await _uow.Tickets.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Ticket), id);

        if (!Enum.TryParse<TicketPriority>(request.Priority, true, out var newPriority))
        {
            throw new BusinessRuleException($"'{request.Priority}' is not a valid priority.");
        }

        ApplyRowVersionCheck(ticket, request.RowVersion);

        var oldPriority = ticket.Priority;
        ticket.Priority = newPriority;
        ticket.UpdatedAtUtc = DateTime.UtcNow;
        _uow.Tickets.Update(ticket);

        await _uow.TicketActivities.AddAsync(new TicketActivity
        {
            TicketId = ticket.Id,
            ActorUserId = _currentUser.UserId,
            ActivityType = ActivityType.PriorityChanged,
            OldValue = oldPriority.ToString(),
            NewValue = newPriority.ToString(),
            CreatedAtUtc = DateTime.UtcNow
        }, ct);

        await SaveWithConcurrencyHandlingAsync(ct);

        return await GetByIdAsync(id, ct);
    }

    public async Task<TicketDetailDto> AssignAsync(int id, AssignTicketRequestDto request, CancellationToken ct = default)
    {
        if (_currentUser.Role != UserRole.Admin)
        {
            throw new ForbiddenException("Only an Admin may assign tickets.");
        }

        var ticket = await _uow.Tickets.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Ticket), id);

        var agent = await _uow.Users.GetByIdAsync(request.AgentUserId, ct);
        if (agent is null || agent.Role != UserRole.SupportAgent || !agent.IsActive)
        {
            throw new BusinessRuleException("The selected user is not an active Support Agent.");
        }

        ApplyRowVersionCheck(ticket, request.RowVersion);

        var oldAgentName = ticket.AssignedAgentId is null ? "Unassigned" : $"User #{ticket.AssignedAgentId}";
        ticket.AssignedAgentId = agent.Id;
        ticket.UpdatedAtUtc = DateTime.UtcNow;
        _uow.Tickets.Update(ticket);

        await _uow.TicketActivities.AddAsync(new TicketActivity
        {
            TicketId = ticket.Id,
            ActorUserId = _currentUser.UserId,
            ActivityType = ActivityType.AssigneeChanged,
            OldValue = oldAgentName,
            NewValue = $"{agent.FirstName} {agent.LastName}",
            CreatedAtUtc = DateTime.UtcNow
        }, ct);

        await SaveWithConcurrencyHandlingAsync(ct);

        return await GetByIdAsync(id, ct);
    }

    // ------------------------------------------------------------------
    // Helpers
    
    private void EnsureCallerCanAccess(Ticket ticket)
    {
        if (!TicketAccessPolicy.CanAccess(_currentUser.Role, _currentUser.UserId, ticket))
        {
            throw new NotFoundException(nameof(Ticket), ticket.Id);
        }
    }

    private void ApplyRowVersionCheck(Ticket ticket, string clientRowVersionBase64)
    {
        if (string.IsNullOrWhiteSpace(clientRowVersionBase64))
        {
            throw new BusinessRuleException("RowVersion is required to update a ticket.");
        }

        byte[] clientRowVersion;
        try
        {
            clientRowVersion = Convert.FromBase64String(clientRowVersionBase64);
        }
        catch (FormatException)
        {
            throw new BusinessRuleException("RowVersion is not a valid value.");
        }

        _uow.Tickets.SetOriginalRowVersion(ticket, clientRowVersion);
    }

    private async Task SaveWithConcurrencyHandlingAsync(CancellationToken ct)
    {
        try
        {
            await _uow.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException(
                "This ticket was modified by someone else since you last loaded it. Please refresh and try again.");
        }
    }

    private static TicketDetailDto BuildDetailDto(Ticket ticket)
    {
        var dto = ticket.ToDetailDtoHeader();
        dto.Comments = ticket.Comments.OrderBy(c => c.CreatedAtUtc).Select(c => c.ToDto()).ToList();
        dto.Timeline = ticket.BuildTimeline();
        dto.TimeEntries = ticket.TimeEntries.OrderByDescending(te => te.WorkDate).Select(te => te.ToDto()).ToList();
        dto.TotalTimeSpentMinutes = ticket.TimeEntries.Sum(te => te.DurationMinutes);
        return dto;
    }
}
