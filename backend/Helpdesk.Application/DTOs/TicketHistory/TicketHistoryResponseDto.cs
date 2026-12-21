
namespace Helpdesk.Application.DTOs.TicketHistory;

public class TicketHistoryResponseDto
{
    public int Id { get; set; }

    public int TicketId { get; set; }

    public int ChangedById { get; set; }

    public string ChangedByName { get; set; } = string.Empty;

    public string Action { get; set; } = string.Empty;

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public DateTime ChangedAt { get; set; }
}
