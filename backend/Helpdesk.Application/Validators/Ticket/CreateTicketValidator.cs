using FluentValidation;
using Helpdesk.Application.DTOs.Tickets;
using Helpdesk.Domain.Enums;

namespace Helpdesk.Application.Validators.Ticket;

public class CreateTicketValidator : AbstractValidator<CreateTicketDto>
{
    public CreateTicketValidator()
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
            .WithMessage("Priority must be Low, Medium, High, or Critical.");
    }

    private static bool BeValidPriority(string priority)
    {
        return Enum.TryParse<TicketPriority>(
                   priority,
                   true,
                   out var result)
               && Enum.IsDefined(result);
    }
}