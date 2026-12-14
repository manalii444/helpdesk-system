using Helpdesk.Application.DTOs.TicketComments;

namespace Helpdesk.Application.Interfaces;

public interface ITicketCommentService
{
    Task<List<TicketCommentResponseDto>> GetByTicketIdAsync(
        int ticketId,
        int userId,
        string userRole);

    Task<TicketCommentResponseDto> AddAsync(
        int ticketId,
        CreateTicketCommentDto request,
        int userId,
        string userRole);
}