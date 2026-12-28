using Helpdesk.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Helpdesk.Application.DTOs.Tickets;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using FluentValidation;

namespace Helpdesk.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly IValidator<TicketSearchDto> _searchValidator;

    public TicketsController(ITicketService ticketService, IValidator<TicketSearchDto> searchValidator)
    {
        _ticketService = ticketService;
        _searchValidator = searchValidator;
    }

    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Create(CreateTicketDto request)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var ticket = await _ticketService.CreateAsync(request, userId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = ticket.Id },
            ticket);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Customer,Agent,Manager,Admin")]
    public async Task<IActionResult> GetById(int id)
    {
        var ticket = await _ticketService.GetByIdAsync(id);

        if (ticket == null)
        {
            return NotFound();
        }

        if (User.IsInRole("Customer"))
        {
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out var userId))
            {
                return Unauthorized();
            }

            if (ticket.CreatedById != userId)
            {
                return Forbid();
            }
        }

        if (User.IsInRole("Agent"))
        {
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out var userId))
            {
                return Unauthorized();
            }

            if (ticket.AssignedToId != userId)
            {
                return Forbid();
            }
        }

        return Ok(ticket);
    }

    [HttpGet("search")]
    [Authorize(Roles = "Customer,Agent,Manager,Admin")]
    public async Task<IActionResult> Search([FromQuery] TicketSearchDto request)
    {
        var validationResult = await _searchValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors.Select(e => new
            {
                Property = e.PropertyName,
                Error = e.ErrorMessage
            }));
        }

        int? createdById = null;
        int? assignedToId = null;

        if (User.IsInRole("Customer") || User.IsInRole("Agent"))
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out var userId))
                return Unauthorized();

            if (User.IsInRole("Customer"))
                createdById = userId;
            else
                assignedToId = userId;
        }

        var result = await _ticketService.SearchAsync(
            request,
            createdById,
            assignedToId);

        return Ok(result);
    }

    [HttpGet("my")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyTickets()
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var tickets = await _ticketService.GetByCreatedByIdAsync(userId);

        return Ok(tickets);
    }

    [HttpGet("assigned")]
    [Authorize(Roles = "Agent")]
    public async Task<IActionResult> GetAssignedTickets()
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var tickets = await _ticketService.GetByAssignedToIdAsync(userId);

        return Ok(tickets);
    }

    [HttpGet]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> GetAll()
    {
        var tickets = await _ticketService.GetAllAsync();

        return Ok(tickets);
    }


    [HttpPut("{id:int}")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<IActionResult> Update(int id, UpdateTicketDto request)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var ticket = await _ticketService.UpdateAsync(
            id,
            request,
            userId);

        if (ticket == null)
        {
            return NotFound();
        }

        return Ok(ticket);
    }


    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Agent,Manager,Admin")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateTicketStatusDto request)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var isAgent = User.IsInRole("Agent");

        var ticket = await _ticketService.UpdateStatusAsync(
            id,
            request,
            userId,
            isAgent);

        if (ticket == null)
        {
            return NotFound();
        }

        return Ok(ticket);
    }
}