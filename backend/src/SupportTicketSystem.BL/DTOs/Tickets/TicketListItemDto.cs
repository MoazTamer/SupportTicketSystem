namespace SupportTicketSystem.BL.DTOs.Tickets;

public class TicketListItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;

    public string CreatedByName { get; set; } = string.Empty;
    public string? AssignedAgentName { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
