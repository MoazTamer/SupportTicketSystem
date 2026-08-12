namespace SupportTicketSystem.BL.DTOs.TimeEntries;

public class TimeEntryDto
{
    public int Id { get; set; }
    public string AgentName { get; set; } = string.Empty;
    public DateOnly WorkDate { get; set; }
    public int DurationMinutes { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class CreateTimeEntryRequestDto
{
    public DateOnly WorkDate { get; set; }

    public int DurationMinutes { get; set; }

    public string? Description { get; set; }
}
