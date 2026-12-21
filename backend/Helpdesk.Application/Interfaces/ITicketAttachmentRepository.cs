using Helpdesk.Domain.Entities;

namespace Helpdesk.Application.Interfaces;

public interface ITicketAttachmentRepository
{
    Task<TicketAttachment?> GetByIdAsync(int id);

    Task<List<TicketAttachment>> GetByTicketIdAsync(int ticketId);

    Task CreateAsync(TicketAttachment attachment);

    Task DeleteAsync(TicketAttachment attachment);
}