namespace Helpdesk.Application.DTOs.Tickets;

public class TicketSearchDto
{
    public string? SearchTerm { get; set; }

    public string? Status { get; set; }

    public string? Priority { get; set; }

    public int? CategoryId { get; set; }

    public DateTime? CreatedFrom { get; set; }

    public DateTime? CreatedTo { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}