namespace SupportTicketSystem.BL.DTOs.Tickets;

public class AssignTicketRequestDto
{
    public int AgentUserId { get; set; }
    public string RowVersion { get; set; } = string.Empty;
}
