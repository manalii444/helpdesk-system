using System.ComponentModel.DataAnnotations;

namespace Helpdesk.Application.DTOs.Tickets;

public class UpdateTicketStatusDto
{
    [Required]
    public string Status { get; set; } = string.Empty;
}