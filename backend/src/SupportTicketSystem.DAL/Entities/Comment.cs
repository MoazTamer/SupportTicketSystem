namespace SupportTicketSystem.DAL.Entities;

public class Comment
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;

    public int AuthorUserId { get; set; }
    public User AuthorUser { get; set; } = null!;

    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}
