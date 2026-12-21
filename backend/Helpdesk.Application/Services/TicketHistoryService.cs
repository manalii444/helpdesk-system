
using Helpdesk.Application.DTOs.TicketHistory;
using Helpdesk.Application.Interfaces;

namespace Helpdesk.Application.Services;

public class TicketHistoryService : ITicketHistoryService
{
    private readonly ITicketHistoryRepository _ticketHistoryRepository;

    public TicketHistoryService(
        ITicketHistoryRepository ticketHistoryRepository)
    {
        _ticketHistoryRepository = ticketHistoryRepository;
    }

    public async Task<IEnumerable<TicketHistoryResponseDto>> GetByTicketIdAsync(
        int ticketId)
    {
        var histories = await _ticketHistoryRepository.GetByTicketIdAsync(ticketId);

        return histories.Select(history => new TicketHistoryResponseDto
        {
            Id = history.Id,
            TicketId = history.TicketId,
            ChangedById = history.ChangedById,
            ChangedByName = history.ChangedBy.FullName,
            Action = history.Action,
            OldValue = history.OldValue,
            NewValue = history.NewValue,
            ChangedAt = history.ChangedAt
        });
    }
}
