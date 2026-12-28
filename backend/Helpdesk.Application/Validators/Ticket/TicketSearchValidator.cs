using FluentValidation;
using Helpdesk.Application.DTOs.Tickets;
using Helpdesk.Domain.Enums;

namespace Helpdesk.Application.Validators.Ticket;

public class TicketSearchValidator : AbstractValidator<TicketSearchDto>
{
    public TicketSearchValidator()
    {
        RuleFor(x => x.SearchTerm)
            .MaximumLength(200);

        RuleFor(x => x.Status)
            .Must(BeValidStatus)
            .When(x => !string.IsNullOrWhiteSpace(x.Status))
            .WithMessage("Invalid ticket status.");

        RuleFor(x => x.Priority)
            .Must(BeValidPriority)
            .When(x => !string.IsNullOrWhiteSpace(x.Priority))
            .WithMessage("Invalid ticket priority.");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0)
            .When(x => x.CategoryId.HasValue);

        RuleFor(x => x.CreatedTo)
            .GreaterThanOrEqualTo(x => x.CreatedFrom)
            .When(x => x.CreatedFrom.HasValue && x.CreatedTo.HasValue)
            .WithMessage("CreatedTo must be greater than or equal to CreatedFrom.");

        RuleFor(x => x.PageNumber)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);
    }

    private static bool BeValidStatus(string? status)
    {
        return Enum.TryParse<TicketStatus>(
                   status,
                   true,
                   out var result)
               && Enum.IsDefined(result);
    }

    private static bool BeValidPriority(string? priority)
    {
        return Enum.TryParse<TicketPriority>(
                   priority,
                   true,
                   out var result)
               && Enum.IsDefined(result);
    }
}