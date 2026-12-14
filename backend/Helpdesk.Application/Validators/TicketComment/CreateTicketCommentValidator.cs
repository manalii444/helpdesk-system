
using FluentValidation;
using Helpdesk.Application.DTOs.TicketComments;

namespace Helpdesk.Application.Validators.TicketComment;

public class CreateTicketCommentValidator
    : AbstractValidator<CreateTicketCommentDto>
{
    public CreateTicketCommentValidator()
    {
        RuleFor(x => x.Comment)
            .NotEmpty()
            .WithMessage("Comment cannot be empty.")
            .MaximumLength(2000)
            .WithMessage("Comment cannot exceed 2000 characters.");
    }
}
