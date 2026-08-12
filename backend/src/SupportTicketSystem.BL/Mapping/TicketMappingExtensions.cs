using SupportTicketSystem.BL.DTOs.Tickets;
using SupportTicketSystem.DAL.Entities;

namespace SupportTicketSystem.BL.Mapping;

public static class TicketMappingExtensions
{
    public static TicketListItemDto ToListItemDto(this Ticket t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Status = t.Status.ToString(),
        Priority = t.Priority.ToString(),
        CreatedByName = $"{t.CreatedByUser.FirstName} {t.CreatedByUser.LastName}",
        AssignedAgentName = t.AssignedAgent is null ? null : $"{t.AssignedAgent.FirstName} {t.AssignedAgent.LastName}",
        CreatedAtUtc = t.CreatedAtUtc,
        UpdatedAtUtc = t.UpdatedAtUtc
    };

    public static TicketDetailDto ToDetailDtoHeader(this Ticket t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        Status = t.Status.ToString(),
        Priority = t.Priority.ToString(),
        CreatedByUserId = t.CreatedByUserId,
        CreatedByName = $"{t.CreatedByUser.FirstName} {t.CreatedByUser.LastName}",
        AssignedAgentId = t.AssignedAgentId,
        AssignedAgentName = t.AssignedAgent is null ? null : $"{t.AssignedAgent.FirstName} {t.AssignedAgent.LastName}",
        CreatedAtUtc = t.CreatedAtUtc,
        UpdatedAtUtc = t.UpdatedAtUtc,
        ResolvedAtUtc = t.ResolvedAtUtc,
        ClosedAtUtc = t.ClosedAtUtc,
        RowVersion = Convert.ToBase64String(t.RowVersion)
    };
}
