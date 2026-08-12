using SupportTicketSystem.BL.DTOs.Comments;
using SupportTicketSystem.BL.DTOs.Tickets;
using SupportTicketSystem.BL.DTOs.TimeEntries;
using SupportTicketSystem.DAL.Entities;

namespace SupportTicketSystem.BL.Mapping;

public static class CommentMappingExtensions
{
    public static CommentDto ToDto(this Comment c) => new()
    {
        Id = c.Id,
        AuthorName = $"{c.AuthorUser.FirstName} {c.AuthorUser.LastName}",
        AuthorRole = c.AuthorUser.Role.ToString(),
        Content = c.Content,
        CreatedAtUtc = c.CreatedAtUtc
    };
}

public static class TimeEntryMappingExtensions
{
    public static TimeEntryDto ToDto(this TimeEntry te) => new()
    {
        Id = te.Id,
        AgentName = $"{te.AgentUser.FirstName} {te.AgentUser.LastName}",
        WorkDate = te.WorkDate,
        DurationMinutes = te.DurationMinutes,
        Description = te.Description,
        CreatedAtUtc = te.CreatedAtUtc
    };
}

public static class TimelineMappingExtensions
{
    public static TimelineEntryDto ToTimelineEntry(this TicketActivity a) => new()
    {
        Type = a.ActivityType.ToString(),
        ActorName = $"{a.ActorUser.FirstName} {a.ActorUser.LastName}",
        OldValue = a.OldValue,
        NewValue = a.NewValue,
        Text = null,
        CreatedAtUtc = a.CreatedAtUtc
    };

    public static TimelineEntryDto ToTimelineEntry(this Comment c) => new()
    {
        Type = "CommentAdded",
        ActorName = $"{c.AuthorUser.FirstName} {c.AuthorUser.LastName}",
        OldValue = null,
        NewValue = null,
        Text = c.Content,
        CreatedAtUtc = c.CreatedAtUtc
    };

    public static TimeEntryDto ToTimelineEntry(this TimeEntry te) => te.ToDto();

    public static List<TimelineEntryDto> BuildTimeline(this Ticket ticket)
    {
        var entries = new List<TimelineEntryDto>();
        entries.AddRange(ticket.Activities.Select(a => a.ToTimelineEntry()));
        entries.AddRange(ticket.Comments.Select(c => c.ToTimelineEntry()));
        return entries.OrderBy(e => e.CreatedAtUtc).ToList();
    }
}
