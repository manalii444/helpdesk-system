using System.ComponentModel.DataAnnotations;

namespace Helpdesk.Application.DTOs.Tickets;

public class CreateTicketDto
{
    [Required]
    [StringLength(150, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [Required]
    public string Priority { get; set; } = "Medium";
}