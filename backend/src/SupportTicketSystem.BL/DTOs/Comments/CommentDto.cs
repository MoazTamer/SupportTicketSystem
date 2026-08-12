namespace SupportTicketSystem.BL.DTOs.Comments;

public class CommentDto
{
    public int Id { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorRole { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

public class CreateCommentRequestDto
{
    public string Content { get; set; } = string.Empty;
}
