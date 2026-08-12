namespace SupportTicketSystem.BL.DTOs.Tickets;

public class TicketQueryDto
{
    public string? SearchTerm { get; set; }
    public string? Status { get; set; }
    public string? Priority { get; set; }

    public string SortBy { get; set; } = "CreatedAtUtc";
    public bool SortDescending { get; set; } = true;

    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
