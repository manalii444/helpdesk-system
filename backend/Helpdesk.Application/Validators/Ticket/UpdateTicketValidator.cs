using FluentValidation;
using Helpdesk.Application.DTOs.Tickets;
using Helpdesk.Domain.Enums;

namespace Helpdesk.Application.Validators.Ticket;

public class UpdateTicketValidator : AbstractValidator<UpdateTicketDto>
{
    public UpdateTicketValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MinimumLength(5)
            .MaximumLength(150);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MinimumLength(10)
            .MaximumLength(2000);

        RuleFor(x => x.CategoryId)
            .GreaterThan(0);

        RuleFor(x => x.Priority)
            .Must(BeValidPriority)
            .WithMessage("Invalid priority.");

        RuleFor(x => x.Status)
            .Must(BeValidStatus)
            .WithMessage("Invalid ticket status.");

        RuleFor(x => x.AssignedToId)
            .GreaterThan(0)
            .When(x => x.AssignedToId.HasValue);
    }

    private static bool BeValidPriority(string priority)
    {
        return Enum.TryParse<TicketPriority>(
                   priority,
                   true,
                   out var result)
               && Enum.IsDefined(result);
    }

    private static bool BeValidStatus(string status)
    {
        return Enum.TryParse<TicketStatus>(
                   status,
                   true,
                   out var result)
               && Enum.IsDefined(result);
    }
}