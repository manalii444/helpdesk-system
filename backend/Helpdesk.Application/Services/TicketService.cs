using Helpdesk.Application.DTOs.Tickets;
using Helpdesk.Application.Interfaces;
using Helpdesk.Domain.Entities;
using Helpdesk.Domain.Enums;

namespace Helpdesk.Application.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUserRepository _userRepository;
    private readonly ITicketHistoryRepository _ticketHistoryRepository;

    public TicketService(
    ITicketRepository ticketRepository,
    ICategoryRepository categoryRepository,
    IUserRepository userRepository,
    ITicketHistoryRepository ticketHistoryRepository)
    {
        _ticketRepository = ticketRepository;
        _categoryRepository = categoryRepository;
        _userRepository = userRepository;
        _ticketHistoryRepository = ticketHistoryRepository;
    }

    public async Task<TicketResponseDto> CreateAsync( CreateTicketDto request, int createdById)
    {
        // Check whether the category exists.
        var category = await _categoryRepository
            .GetByIdAsync(request.CategoryId);

        if (category == null)
        {
            throw new KeyNotFoundException("Category not found.");
        }

        // Validate priority.
        if (!Enum.TryParse<TicketPriority>(
                request.Priority,
                true,
                out var priority)
            || !Enum.IsDefined(priority))
        {
            throw new ArgumentException("Invalid ticket priority.");
        }

        // Create the ticket.
        var ticket = new Ticket
        {
            TicketNumber = $"TKT-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
            Title = request.Title,
            Description = request.Description,
            CategoryId = request.CategoryId,
            Category = category,
            Priority = priority,
            Status = TicketStatus.New,
            CreatedById = createdById
        };

        await _ticketRepository.ExecuteInTransactionAsync(async () =>
        {
            await _ticketRepository.CreateAsync(ticket);

            var history = new TicketHistory
            {
                TicketId = ticket.Id,
                ChangedById = createdById,
                Action = "Created",
                OldValue = null,
                NewValue = $"Ticket {ticket.TicketNumber} was created.",
                ChangedAt = DateTime.UtcNow
            };

            await _ticketHistoryRepository.CreateAsync(history);

            return true;
        });

        // Retrieve the saved ticket with related information.
        var createdTicket = await _ticketRepository
            .GetByIdAsync(ticket.Id);

        if (createdTicket == null)
        {
            throw new InvalidOperationException(
                "Ticket could not be retrieved after creation.");
        }

        // Map entity to response DTO.
        return new TicketResponseDto
        {
            Id = createdTicket.Id,
            CreatedById = createdTicket.CreatedById,
            AssignedToId = createdTicket.AssignedToId,
            TicketNumber = createdTicket.TicketNumber,
            Title = createdTicket.Title,
            Description = createdTicket.Description,
            Category = createdTicket.Category.Name,
            Priority = createdTicket.Priority.ToString(),
            Status = createdTicket.Status.ToString(),
            CreatedBy = createdTicket.CreatedBy.FullName,
            AssignedTo = createdTicket.AssignedTo?.FullName,
            CreatedAt = createdTicket.CreatedAt,
            UpdatedAt = createdTicket.UpdatedAt
        };
    }

    public async Task<TicketResponseDto?> GetByIdAsync(int id)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);

        if (ticket == null)
        {
            return null;
        }

        return new TicketResponseDto
        {
            Id = ticket.Id,
            CreatedById = ticket.CreatedById,
            AssignedToId = ticket.AssignedToId,
            TicketNumber = ticket.TicketNumber,
            Title = ticket.Title,
            Description = ticket.Description,
            Category = ticket.Category.Name,
            Priority = ticket.Priority.ToString(),
            Status = ticket.Status.ToString(),
            CreatedBy = ticket.CreatedBy.FullName,
            AssignedTo = ticket.AssignedTo?.FullName,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt
        };
    }

    public async Task<IEnumerable<TicketResponseDto>> GetAllAsync()
    {
        var tickets = await _ticketRepository.GetAllAsync();

        return tickets.Select(ticket => new TicketResponseDto
        {
            Id = ticket.Id,
            CreatedById = ticket.CreatedById,
            AssignedToId = ticket.AssignedToId,
            TicketNumber = ticket.TicketNumber,
            Title = ticket.Title,
            Description = ticket.Description,
            Category = ticket.Category.Name,
            Priority = ticket.Priority.ToString(),
            Status = ticket.Status.ToString(),
            CreatedBy = ticket.CreatedBy.FullName,
            AssignedTo = ticket.AssignedTo?.FullName,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt
        }).ToList();
    }

    public async Task<IEnumerable<TicketResponseDto>> GetByAssignedToIdAsync(int userId)
    {
        var tickets = await _ticketRepository.GetByAssignedToIdAsync(userId);

        return tickets.Select(ticket => new TicketResponseDto
        {
            Id = ticket.Id,
            CreatedById = ticket.CreatedById,
            AssignedToId = ticket.AssignedToId,
            TicketNumber = ticket.TicketNumber,
            Title = ticket.Title,
            Description = ticket.Description,
            Category = ticket.Category.Name,
            Priority = ticket.Priority.ToString(),
            Status = ticket.Status.ToString(),
            CreatedBy = ticket.CreatedBy.FullName,
            AssignedTo = ticket.AssignedTo?.FullName,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt
        }).ToList();
    }

    public async Task<IEnumerable<TicketResponseDto>> GetByCreatedByIdAsync(int userId)
    {
        var tickets = await _ticketRepository.GetByCreatedByIdAsync(userId);

        return tickets.Select(ticket => new TicketResponseDto
        {
            Id = ticket.Id,
            CreatedById = ticket.CreatedById,
            AssignedToId = ticket.AssignedToId,
            TicketNumber = ticket.TicketNumber,
            Title = ticket.Title,
            Description = ticket.Description,
            Category = ticket.Category.Name,
            Priority = ticket.Priority.ToString(),
            Status = ticket.Status.ToString(),
            CreatedBy = ticket.CreatedBy.FullName,
            AssignedTo = ticket.AssignedTo?.FullName,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt
        }).ToList();
    }

    public async Task<PaginatedTicketResponseDto> SearchAsync(TicketSearchDto request, int? createdById = null, int? assignedToId = null)
    {
        var (tickets, totalCount) = await _ticketRepository.SearchAsync(
            request.SearchTerm,
            request.Status,
            request.Priority,
            request.CategoryId,
            request.CreatedFrom,
            request.CreatedTo,
            request.PageNumber,
            request.PageSize,
            createdById,
            assignedToId);

        var ticketDtos = tickets.Select(ticket => new TicketResponseDto
        {
            Id = ticket.Id,
            CreatedById = ticket.CreatedById,
            AssignedToId = ticket.AssignedToId,
            TicketNumber = ticket.TicketNumber,
            Title = ticket.Title,
            Description = ticket.Description,
            Category = ticket.Category.Name,
            Priority = ticket.Priority.ToString(),
            Status = ticket.Status.ToString(),
            CreatedBy = ticket.CreatedBy.FullName,
            AssignedTo = ticket.AssignedTo?.FullName,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt
        }).ToList();

        return new PaginatedTicketResponseDto
        {
            Tickets = ticketDtos,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(
                (double)totalCount / request.PageSize)
        };
    }

    public async Task<TicketResponseDto?> UpdateAsync(int id, UpdateTicketDto request, int userId)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);

        if (ticket == null)
        {
            return null;
        }

        var oldTitle = ticket.Title;
        var oldDescription = ticket.Description;
        var oldCategory = ticket.Category.Name;
        var oldPriority = ticket.Priority.ToString();
        var oldStatus = ticket.Status.ToString();
        var oldAssignedTo = ticket.AssignedTo?.FullName;
        var oldAssignedToId = ticket.AssignedToId;

        var category = await _categoryRepository.GetByIdAsync(
            request.CategoryId);

        if (category == null)
        {
            throw new KeyNotFoundException("Category not found.");
        }

        if (!Enum.TryParse<TicketPriority>(request.Priority, true, out var priority) || !Enum.IsDefined(priority))
        {
            throw new ArgumentException("Invalid ticket priority.");
        }

        if (!Enum.TryParse<TicketStatus>(request.Status, true, out var status) || !Enum.IsDefined(status))
        {
            throw new ArgumentException("Invalid ticket status.");
        }

        User? assignedAgent = null;
        var newAssignedTo = (string?)null;

        if (request.AssignedToId.HasValue)
        {
            assignedAgent = await _userRepository.GetByIdAsync(
                request.AssignedToId.Value);

            if (assignedAgent == null)
            {
                throw new KeyNotFoundException("Assigned user not found.");
            }

            if (assignedAgent.Role.Name != "Agent")
            {
                throw new ArgumentException(
                    "Tickets can only be assigned to users with the Agent role.");
            }

            newAssignedTo = assignedAgent.FullName;
        }

        var historyEntries = new List<TicketHistory>();

        void AddHistory(string action, string? oldValue, string? newValue)
        {
            historyEntries.Add(new TicketHistory
            {
                TicketId = ticket.Id,
                ChangedById = userId,
                Action = action,
                OldValue = oldValue,
                NewValue = newValue,
                ChangedAt = DateTime.UtcNow
            });
        }

        if (oldTitle != request.Title)
            AddHistory("TitleChanged", oldTitle, request.Title);

        if (oldDescription != request.Description)
            AddHistory("DescriptionChanged", oldDescription, request.Description);

        if (oldCategory != category.Name)
            AddHistory("CategoryChanged", oldCategory, category.Name);

        if (oldPriority != priority.ToString())
            AddHistory("PriorityChanged", oldPriority, priority.ToString());

        if (oldStatus != status.ToString())
            AddHistory("StatusChanged", oldStatus, status.ToString());

        if (oldAssignedToId != request.AssignedToId)
        {
            string action;

            if (oldAssignedToId == null)
                action = "Assigned";
            else if (request.AssignedToId == null)
                action = "Unassigned";
            else
                action = "Reassigned";

            AddHistory(action, oldAssignedTo, newAssignedTo);
        }

        ticket.Title = request.Title;
        ticket.Description = request.Description;
        ticket.CategoryId = request.CategoryId;
        ticket.Category = category;
        ticket.Priority = priority;
        ticket.Status = status;
        ticket.AssignedToId = request.AssignedToId;
        ticket.AssignedTo = assignedAgent;
        ticket.UpdatedAt = DateTime.UtcNow;

        await _ticketRepository.ExecuteInTransactionAsync(async () =>
        {
            await _ticketRepository.UpdateAsync(ticket);

            foreach (var history in historyEntries)
            {
                await _ticketHistoryRepository.CreateAsync(history);
            }

            return true;
        });

        var updatedTicket = await _ticketRepository.GetByIdAsync(id);

        if (updatedTicket == null)
        {
            return null;
        }

        return new TicketResponseDto
        {
            Id = updatedTicket.Id,
            CreatedById = updatedTicket.CreatedById,
            AssignedToId = updatedTicket.AssignedToId,
            TicketNumber = updatedTicket.TicketNumber,
            Title = updatedTicket.Title,
            Description = updatedTicket.Description,
            Category = updatedTicket.Category.Name,
            Priority = updatedTicket.Priority.ToString(),
            Status = updatedTicket.Status.ToString(),
            CreatedBy = updatedTicket.CreatedBy.FullName,
            AssignedTo = updatedTicket.AssignedTo?.FullName,
            CreatedAt = updatedTicket.CreatedAt,
            UpdatedAt = updatedTicket.UpdatedAt
        };
    }

    public async Task<TicketResponseDto?> UpdateStatusAsync(int id, UpdateTicketStatusDto request, int userId, bool isAgent)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);

        if (ticket == null)
        {
            return null;
        }

        var oldStatus = ticket.Status.ToString();

        // Ensure Agent can update only assigned tickets.
        if (isAgent && ticket.AssignedToId != userId)
        {
            throw new UnauthorizedAccessException(
                "You can only update tickets assigned to you.");
        }

        // Validate ticket status.
        if (!Enum.TryParse<TicketStatus>(
                request.Status,
                true,
                out var status)
            || !Enum.IsDefined(status))
        {
            throw new ArgumentException("Invalid ticket status.");
        }

        if (oldStatus != status.ToString())
        {
            var history = new TicketHistory
            {
                TicketId = ticket.Id,
                ChangedById = userId,
                Action = "StatusChanged",
                OldValue = oldStatus,
                NewValue = status.ToString(),
                ChangedAt = DateTime.UtcNow
            };

            await _ticketRepository.ExecuteInTransactionAsync(async () =>
            {
                ticket.Status = status;
                ticket.UpdatedAt = DateTime.UtcNow;

                await _ticketRepository.UpdateAsync(ticket);
                await _ticketHistoryRepository.CreateAsync(history);

                return true;
            });
        }

        var updatedTicket = await _ticketRepository.GetByIdAsync(id);

        if (updatedTicket == null)
        {
            return null;
        }

        return new TicketResponseDto
        {
            Id = updatedTicket.Id,
            CreatedById = updatedTicket.CreatedById,
            AssignedToId = updatedTicket.AssignedToId,
            TicketNumber = updatedTicket.TicketNumber,
            Title = updatedTicket.Title,
            Description = updatedTicket.Description,
            Category = updatedTicket.Category.Name,
            Priority = updatedTicket.Priority.ToString(),
            Status = updatedTicket.Status.ToString(),
            CreatedBy = updatedTicket.CreatedBy.FullName,
            AssignedTo = updatedTicket.AssignedTo?.FullName,
            CreatedAt = updatedTicket.CreatedAt,
            UpdatedAt = updatedTicket.UpdatedAt
        };
    }
}