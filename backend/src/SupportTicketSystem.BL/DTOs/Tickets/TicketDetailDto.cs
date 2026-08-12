using SupportTicketSystem.BL.DTOs.Comments;
using SupportTicketSystem.BL.DTOs.TimeEntries;

namespace SupportTicketSystem.BL.DTOs.Tickets;

public class TicketDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;

    public int CreatedByUserId { get; set; }
    public string CreatedByName { get; set; } = string.Empty;

    public int? AssignedAgentId { get; set; }
    public string? AssignedAgentName { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }
    public DateTime? ClosedAtUtc { get; set; }

    public string RowVersion { get; set; } = string.Empty;

    public List<CommentDto> Comments { get; set; } = new();
    public List<TimelineEntryDto> Timeline { get; set; } = new();
    public List<TimeEntryDto> TimeEntries { get; set; } = new();

    public int TotalTimeSpentMinutes { get; set; }
}

public class TimelineEntryDto
{
    public string Type { get; set; } = string.Empty; 
    public string ActorName { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string? Text { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
