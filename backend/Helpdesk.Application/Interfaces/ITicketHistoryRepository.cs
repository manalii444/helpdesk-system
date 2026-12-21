
using Helpdesk.Domain.Entities;

namespace Helpdesk.Application.Interfaces;

public interface ITicketHistoryRepository
{
    Task CreateAsync(TicketHistory history);

    Task<List<TicketHistory>> GetByTicketIdAsync(int ticketId);
}
