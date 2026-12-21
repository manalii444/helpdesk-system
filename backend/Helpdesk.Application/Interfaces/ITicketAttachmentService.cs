using Helpdesk.Application.DTOs.TicketAttachments;
using Microsoft.AspNetCore.Http;

namespace Helpdesk.Application.Interfaces;

public interface ITicketAttachmentService
{
    Task<bool> TicketExistsAsync(int ticketId);

    Task<TicketAttachmentResponseDto> UploadAsync(int ticketId, int uploadedById, IFormFile file);

    Task<IEnumerable<TicketAttachmentResponseDto>> GetByTicketIdAsync(int ticketId);

    Task<(byte[] FileBytes, string ContentType, string FileName)?> DownloadAsync(int attachmentId);
}