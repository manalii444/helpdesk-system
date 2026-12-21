namespace Helpdesk.Application.DTOs.TicketAttachments;

public class TicketAttachmentResponseDto
{
    public int Id { get; set; }

    public int TicketId { get; set; }

    public int UploadedById { get; set; }

    public string UploadedByName { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public DateTime UploadedAt { get; set; }
}