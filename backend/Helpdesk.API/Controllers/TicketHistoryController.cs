using Helpdesk.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Helpdesk.API.Controllers;

[ApiController]
[Route("api/tickets/{ticketId:int}/history")]
[Authorize(Roles = "Customer,Agent,Manager,Admin")]
public class TicketHistoryController : ControllerBase
{
    private readonly ITicketHistoryService _historyService;
    private readonly ITicketService _ticketService;

    public TicketHistoryController(
        ITicketHistoryService historyService,
        ITicketService ticketService)
    {
        _historyService = historyService;
        _ticketService = ticketService;
    }

    [HttpGet]
    public async Task<IActionResult> GetByTicketId(int ticketId)
    {
        var ticket = await _ticketService.GetByIdAsync(ticketId);

        if (ticket == null)
        {
            return NotFound("Ticket not found.");
        }

        if (User.IsInRole("Admin") || User.IsInRole("Manager"))
        {
            var history = await _historyService.GetByTicketIdAsync(ticketId);
            return Ok(history);
        }

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int userId))
        {
            return Unauthorized();
        }

        if (User.IsInRole("Customer") && ticket.CreatedById != userId)
        {
            return Forbid();
        }

        if (User.IsInRole("Agent") && ticket.AssignedToId != userId)
        {
            return Forbid();
        }

        var ticketHistory = await _historyService.GetByTicketIdAsync(ticketId);

        return Ok(ticketHistory);
    }
}