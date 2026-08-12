namespace SupportTicketSystem.BL.DTOs.Tickets;

public class UpdateTicketStatusRequestDto
{
    public string Status { get; set; } = string.Empty;

    public string RowVersion { get; set; } = string.Empty;
}
