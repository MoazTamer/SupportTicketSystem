using FluentValidation;
using SupportTicketSystem.BL.DTOs.Comments;
using SupportTicketSystem.BL.DTOs.TimeEntries;

namespace SupportTicketSystem.BL.Validators.Tickets;

public class CreateCommentRequestValidator : AbstractValidator<CreateCommentRequestDto>
{
    public CreateCommentRequestValidator()
    {
        RuleFor(x => x.Content).NotEmpty().MaximumLength(2000);
    }
}

public class CreateTimeEntryRequestValidator : AbstractValidator<CreateTimeEntryRequestDto>
{
    public CreateTimeEntryRequestValidator()
    {
        RuleFor(x => x.DurationMinutes).InclusiveBetween(1, 24 * 60);
        RuleFor(x => x.WorkDate).NotEmpty().LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow));
        RuleFor(x => x.Description).MaximumLength(1000);
    }
}
