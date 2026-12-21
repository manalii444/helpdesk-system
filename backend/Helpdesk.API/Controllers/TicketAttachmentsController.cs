using Helpdesk.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Helpdesk.Application.DTOs.Tickets;

namespace Helpdesk.API.Controllers;

[ApiController]
[Route("api/tickets/{ticketId:int}/attachments")]
[Authorize(Roles = "Customer,Agent,Manager,Admin")]
public class TicketAttachmentsController : ControllerBase
{
    private readonly ITicketAttachmentService _attachmentService;
    private readonly ITicketService _ticketService;

    public TicketAttachmentsController(
        ITicketAttachmentService attachmentService,
        ITicketService ticketService)
    {
        _attachmentService = attachmentService;
        _ticketService = ticketService;
    }

    private async Task<TicketResponseDto?> GetTicketAsync(int ticketId)
    {
        return await _ticketService.GetByIdAsync(ticketId);
    }

    private async Task<bool> CanAccessTicketAsync(int ticketId)
    {
        var ticket = await _ticketService.GetByIdAsync(ticketId);

        if (ticket == null)
        {
            return false;
        }

        if (User.IsInRole("Admin") || User.IsInRole("Manager"))
        {
            return true;
        }

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int userId))
        {
            return false;
        }

        if (User.IsInRole("Customer"))
        {
            return ticket.CreatedById == userId;
        }

        if (User.IsInRole("Agent"))
        {
            return ticket.AssignedToId == userId;
        }

        return false;
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload(int ticketId, IFormFile file)
    {
        var ticket = await GetTicketAsync(ticketId);

        if (ticket == null)
        {
            return NotFound("Ticket not found.");
        }

        if (!await CanAccessTicketAsync(ticketId))
        {
            return Forbid();
        }

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int userId))
        {
            return Unauthorized();
        }

        var attachment = await _attachmentService.UploadAsync(
            ticketId,
            userId,
            file);

        return Ok(attachment);
    }

    [HttpGet]
    public async Task<IActionResult> GetByTicketId(int ticketId)
    {
        var ticket = await GetTicketAsync(ticketId);

        if (ticket == null)
        {
            return NotFound("Ticket not found.");
        }

        if (!await CanAccessTicketAsync(ticketId))
        {
            return Forbid();
        }

        var attachments =
            await _attachmentService.GetByTicketIdAsync(ticketId);

        return Ok(attachments);
    }

    [HttpGet("{attachmentId:int}/download")]
    public async Task<IActionResult> Download(int ticketId, int attachmentId)
    {
        var ticket = await GetTicketAsync(ticketId);

        if (ticket == null)
        {
            return NotFound("Ticket not found.");
        }

        if (!await CanAccessTicketAsync(ticketId))
        {
            return Forbid();
        }

        var attachments =
            await _attachmentService.GetByTicketIdAsync(ticketId);

        if (!attachments.Any(a => a.Id == attachmentId))
        {
            return NotFound();
        }

        var result = await _attachmentService.DownloadAsync(attachmentId);

        if (result == null)
        {
            return NotFound();
        }

        return File(
            result.Value.FileBytes,
            result.Value.ContentType,
            result.Value.FileName);
    }
}