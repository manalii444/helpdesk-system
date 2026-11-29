
using Helpdesk.Domain.Entities;

namespace Helpdesk.Application.Interfaces;

public interface IRoleRepository
{
    Task<IEnumerable<Role>> GetAllAsync();

    Task<Role?> GetByIdAsync(int id);

    Task<Role?> GetByNameAsync(string name);

    Task<Role> AddAsync(Role role);
}
