using FluentValidation;
using SupportTicketSystem.BL.DTOs.Tickets;
using SupportTicketSystem.Common.Enums;

namespace SupportTicketSystem.BL.Validators.Tickets;

public class CreateTicketRequestValidator : AbstractValidator<CreateTicketRequestDto>
{
    public CreateTicketRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.Priority)
            .Must(p => string.IsNullOrEmpty(p) || Enum.TryParse<TicketPriority>(p, true, out _))
            .WithMessage("Priority must be one of: Low, Medium, High, Critical.");
    }
}
