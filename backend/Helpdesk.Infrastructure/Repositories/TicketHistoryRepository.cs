
using Helpdesk.Application.Interfaces;
using Helpdesk.Domain.Entities;
using Helpdesk.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Infrastructure.Repositories;

public class TicketHistoryRepository : ITicketHistoryRepository
{
    private readonly ApplicationDbContext _context;

    public TicketHistoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(TicketHistory history)
    {
        await _context.TicketHistories.AddAsync(history);
        await _context.SaveChangesAsync();
    }

    public async Task<List<TicketHistory>> GetByTicketIdAsync(int ticketId)
    {
        return await _context.TicketHistories
            .Where(h => h.TicketId == ticketId)
            .Include(h => h.ChangedBy)
            .OrderByDescending(h => h.ChangedAt)
            .ToListAsync();
    }
}
