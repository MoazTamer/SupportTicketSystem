using SupportTicketSystem.Common.Enums;

namespace SupportTicketSystem.DAL.Entities;

public class TicketActivity
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;

    public int ActorUserId { get; set; }
    public User ActorUser { get; set; } = null!;

    public ActivityType ActivityType { get; set; }

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
