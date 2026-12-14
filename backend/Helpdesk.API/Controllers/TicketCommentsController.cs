
using Helpdesk.Application.DTOs.TicketComments;
using Helpdesk.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using FluentValidation;

namespace Helpdesk.API.Controllers;

[ApiController]
[Route("api/tickets/{ticketId:int}/comments")]
[Authorize(Roles = "Customer,Agent,Manager,Admin")]
public class TicketCommentsController : ControllerBase
{
    private readonly ITicketCommentService _commentService;
    private readonly IValidator<CreateTicketCommentDto> _commentValidator;

    public TicketCommentsController(ITicketCommentService commentService, IValidator<CreateTicketCommentDto> commentValidator)
    {
        _commentService = commentService;
        _commentValidator = commentValidator;
    }

    [HttpGet]
    public async Task<IActionResult> GetByTicketId(int ticketId)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var userRole = User.FindFirstValue(ClaimTypes.Role);

        if (string.IsNullOrEmpty(userRole))
        {
            return Forbid();
        }

        var comments = await _commentService.GetByTicketIdAsync(
            ticketId,
            userId,
            userRole);

        return Ok(comments);
    }

    [HttpPost]
    public async Task<IActionResult> Add(int ticketId, CreateTicketCommentDto request)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var userRole = User.FindFirstValue(ClaimTypes.Role);

        if (string.IsNullOrEmpty(userRole))
        {
            return Forbid();
        }

        var validationResult = await _commentValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors.Select(e => new
            {
                Property = e.PropertyName,
                Error = e.ErrorMessage
            }));
        }

        var comment = await _commentService.AddAsync( ticketId, request, userId, userRole);

        return Ok(comment);
    }
}
