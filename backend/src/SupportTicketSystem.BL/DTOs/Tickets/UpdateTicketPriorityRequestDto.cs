namespace SupportTicketSystem.BL.DTOs.Tickets;

public class UpdateTicketPriorityRequestDto
{
    public string Priority { get; set; } = string.Empty;
    public string RowVersion { get; set; } = string.Empty;
}
