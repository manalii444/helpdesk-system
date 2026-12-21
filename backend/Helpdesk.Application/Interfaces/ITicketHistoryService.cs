
using Helpdesk.Application.DTOs.TicketHistory;

namespace Helpdesk.Application.Interfaces;

public interface ITicketHistoryService
{
    Task<IEnumerable<TicketHistoryResponseDto>> GetByTicketIdAsync(int ticketId);
}
