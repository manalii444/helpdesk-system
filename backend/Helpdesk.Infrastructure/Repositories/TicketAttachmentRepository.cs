using Helpdesk.Application.Interfaces;
using Helpdesk.Domain.Entities;
using Helpdesk.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Infrastructure.Repositories;

public class TicketAttachmentRepository : ITicketAttachmentRepository
{
    private readonly ApplicationDbContext _context;

    public TicketAttachmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TicketAttachment?> GetByIdAsync(int id)
    {
        return await _context.TicketAttachments
            .Include(a => a.Ticket)
            .Include(a => a.UploadedBy)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<List<TicketAttachment>> GetByTicketIdAsync(int ticketId)
    {
        return await _context.TicketAttachments
            .Where(a => a.TicketId == ticketId)
            .Include(a => a.UploadedBy)
            .ToListAsync();
    }

    public async Task CreateAsync(TicketAttachment attachment)
    {
        await _context.TicketAttachments.AddAsync(attachment);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(TicketAttachment attachment)
    {
        _context.TicketAttachments.Remove(attachment);
        await _context.SaveChangesAsync();
    }
}