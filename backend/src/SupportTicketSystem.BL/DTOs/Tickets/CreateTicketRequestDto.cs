namespace SupportTicketSystem.BL.DTOs.Tickets;

public class CreateTicketRequestDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = "Medium";
}
