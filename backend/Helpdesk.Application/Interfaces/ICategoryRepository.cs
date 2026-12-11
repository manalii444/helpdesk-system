using Helpdesk.Domain.Entities;

namespace Helpdesk.Application.Interfaces;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(int id);

    Task<List<Category>> GetAllAsync();
}