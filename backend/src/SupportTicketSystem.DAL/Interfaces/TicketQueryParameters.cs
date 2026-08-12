using SupportTicketSystem.Common.Enums;

namespace SupportTicketSystem.DAL.Interfaces;

public class TicketQueryParameters
{
    public string? SearchTerm { get; set; }

    public TicketStatus? Status { get; set; }
    public TicketPriority? Priority { get; set; }

    public int? CreatedByUserId { get; set; }

    public int? AssignedAgentId { get; set; }

    public string SortBy { get; set; } = "CreatedAtUtc"; 
    public bool SortDescending { get; set; } = true;

    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
