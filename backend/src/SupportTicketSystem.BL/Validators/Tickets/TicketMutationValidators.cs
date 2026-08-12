using FluentValidation;
using SupportTicketSystem.BL.DTOs.Tickets;
using SupportTicketSystem.Common.Enums;

namespace SupportTicketSystem.BL.Validators.Tickets;

public class UpdateTicketStatusRequestValidator : AbstractValidator<UpdateTicketStatusRequestDto>
{
    public UpdateTicketStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(s => Enum.TryParse<TicketStatus>(s, true, out _))
            .WithMessage("Status must be one of: Open, InProgress, Resolved, Closed.");

        RuleFor(x => x.RowVersion).NotEmpty().WithMessage("RowVersion is required (send back the value from the last GET).");
    }
}

public class UpdateTicketPriorityRequestValidator : AbstractValidator<UpdateTicketPriorityRequestDto>
{
    public UpdateTicketPriorityRequestValidator()
    {
        RuleFor(x => x.Priority)
            .NotEmpty()
            .Must(p => Enum.TryParse<TicketPriority>(p, true, out _))
            .WithMessage("Priority must be one of: Low, Medium, High, Critical.");

        RuleFor(x => x.RowVersion).NotEmpty();
    }
}

public class AssignTicketRequestValidator : AbstractValidator<AssignTicketRequestDto>
{
    public AssignTicketRequestValidator()
    {
        RuleFor(x => x.AgentUserId).GreaterThan(0);
        RuleFor(x => x.RowVersion).NotEmpty();
    }
}
