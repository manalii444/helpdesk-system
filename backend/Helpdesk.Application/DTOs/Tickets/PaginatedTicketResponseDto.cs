namespace Helpdesk.Application.DTOs.Tickets;

public class PaginatedTicketResponseDto
{
    public IEnumerable<TicketResponseDto> Tickets { get; set; }
        = new List<TicketResponseDto>();

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }

    public int TotalPages { get; set; }
}