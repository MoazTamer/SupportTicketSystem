namespace SupportTicketSystem.DAL.Entities;

public class TimeEntry
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;

    public int AgentUserId { get; set; }
    public User AgentUser { get; set; } = null!;

    public DateOnly WorkDate { get; set; }
    public int DurationMinutes { get; set; }
    public string? Description { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
