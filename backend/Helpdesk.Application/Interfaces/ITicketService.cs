using Helpdesk.Application.DTOs.Tickets;

namespace Helpdesk.Application.Interfaces;

public interface ITicketService
{
    Task<TicketResponseDto> CreateAsync(CreateTicketDto request, int createdById);

    Task<TicketResponseDto?> GetByIdAsync(int id);

    Task<IEnumerable<TicketResponseDto>> GetAllAsync();

    Task<IEnumerable<TicketResponseDto>> GetByCreatedByIdAsync(int userId);

    Task<IEnumerable<TicketResponseDto>> GetByAssignedToIdAsync(int userId);

    Task<PaginatedTicketResponseDto> SearchAsync(TicketSearchDto request, int? createdById = null, int? assignedToId = null);

    Task<TicketResponseDto?> UpdateAsync(int id, UpdateTicketDto request, int userId);

    Task<TicketResponseDto?> UpdateStatusAsync(int id, UpdateTicketStatusDto request, int userId, bool isAgent);
}