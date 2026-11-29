
using Helpdesk.Application.DTOs.Role;

namespace Helpdesk.Application.Interfaces;

public interface IRoleService
{
    Task<IEnumerable<RoleResponseDto>> GetAllAsync();

    Task<RoleResponseDto?> GetByIdAsync(int id);

    Task<RoleResponseDto> CreateAsync(CreateRoleDto dto);
}
