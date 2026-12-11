
using Helpdesk.Application.DTOs.Role;
using Helpdesk.Application.Interfaces;
using Helpdesk.Domain.Entities;

namespace Helpdesk.Application.Services;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _roleRepository;

    public RoleService(IRoleRepository roleRepository)
    {
        _roleRepository = roleRepository;
    }

    public async Task<IEnumerable<RoleResponseDto>> GetAllAsync()
    {
        var roles = await _roleRepository.GetAllAsync();

        return roles.Select(role => new RoleResponseDto
        {
            Id = role.Id,
            Name = role.Name
        });
    }

    public async Task<RoleResponseDto?> GetByIdAsync(int id)
    {
        var role = await _roleRepository.GetByIdAsync(id);

        if (role == null)
            return null;

        return new RoleResponseDto
        {
            Id = role.Id,
            Name = role.Name
        };
    }

    public async Task<RoleResponseDto> CreateAsync(CreateRoleDto dto)
    {
        var existingRole = await _roleRepository.GetByNameAsync(dto.Name);

        if (existingRole != null)
        {
            throw new InvalidOperationException(
                "A role with this name already exists.");
        }

        var role = new Role
        {
            Name = dto.Name.Trim()
        };

        var createdRole = await _roleRepository.AddAsync(role);

        return new RoleResponseDto
        {
            Id = createdRole.Id,
            Name = createdRole.Name
        };
    }
}
