using Helpdesk.Domain.Entities;

namespace Helpdesk.Application.Interfaces;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(int id);

    Task<List<Ticket>> GetAllAsync();

    Task<List<Ticket>> GetByCreatedByIdAsync(int userId);

    Task<List<Ticket>> GetByAssignedToIdAsync(int userId);

    Task<(List<Ticket> Tickets, int TotalCount)> SearchAsync(string? searchTerm, string? status, string? priority,
        int? categoryId, DateTime? createdFrom, DateTime? createdTo, int pageNumber, int pageSize, int? createdById = null, int? assignedToId = null);


    Task CreateAsync(Ticket ticket);

    Task UpdateAsync(Ticket ticket);

    Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation);
}