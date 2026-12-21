using Helpdesk.Application.Interfaces;
using Helpdesk.Application.DTOs.TicketAttachments;
using Helpdesk.Application.Settings;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Hosting;

namespace Helpdesk.Application.Services;

public class TicketAttachmentService : ITicketAttachmentService
{
    private readonly ITicketAttachmentRepository _attachmentRepository;
    private readonly ITicketRepository _ticketRepository;
    private readonly AttachmentSettings _attachmentSettings;
    private readonly IWebHostEnvironment _environment;

    public TicketAttachmentService(ITicketAttachmentRepository attachmentRepository, ITicketRepository ticketRepository, IOptions<AttachmentSettings> attachmentOptions, IWebHostEnvironment environment)
    {
        _attachmentRepository = attachmentRepository;
        _ticketRepository = ticketRepository;
        _attachmentSettings = attachmentOptions.Value;
        _environment = environment;
    }

    public async Task<TicketAttachmentResponseDto> UploadAsync(int ticketId, int uploadedById, IFormFile file)
    {
        // 1. Check whether the ticket exists
        var ticket = await _ticketRepository.GetByIdAsync(ticketId);

        if (ticket == null)
        {
            throw new KeyNotFoundException("Ticket not found.");
        }

        // 2. Validate the file
        if (file == null || file.Length == 0)
        {
            throw new ArgumentException("Please select a valid file.");
        }

        var maxFileSize = _attachmentSettings.MaxFileSizeInMB * 1024L * 1024L;

        if (file.Length > maxFileSize)
        {
            throw new ArgumentException(
                $"File size cannot exceed {_attachmentSettings.MaxFileSizeInMB} MB.");
        }

        // 3. Validate file extension
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };

        var originalFileName = Path.GetFileName(file.FileName);
        var extension = Path.GetExtension(originalFileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
        {
            throw new ArgumentException("This file type is not allowed.");
        }

        var isValidContent = await IsValidFileContentAsync(file, extension);

        if (!isValidContent)
        {
            throw new ArgumentException(
                "The file content does not match its extension or the file type is not yet supported.");
        }

        // 4. Generate a safe stored filename
        var storedFileName = $"{Guid.NewGuid():N}{extension}";

        // 5. Create the storage directory
        var storageRoot = Path.GetFullPath(
            Path.Combine(
                _environment.ContentRootPath,
                _attachmentSettings.StoragePath));

        var contentRoot = Path.GetFullPath(_environment.ContentRootPath);

        var relativePath = Path.GetRelativePath(contentRoot, storageRoot);

        if (relativePath == "." ||
            relativePath == ".." ||
            relativePath.StartsWith(
                ".." + Path.DirectorySeparatorChar,
                StringComparison.Ordinal) ||
            Path.IsPathRooted(relativePath))
        {
            throw new InvalidOperationException(
                "Invalid attachment storage path.");
        }

        Directory.CreateDirectory(storageRoot);

        var filePath = Path.Combine(storageRoot, storedFileName);

        // 6. Save the physical file
        await using (var stream = new FileStream(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None))
        {
            await file.CopyToAsync(stream);
        }

        // 7. Save attachment metadata in the database
        var attachment = new Helpdesk.Domain.Entities.TicketAttachment
        {
            TicketId = ticketId,
            UploadedById = uploadedById,
            FileName = originalFileName,
            StoredFileName = storedFileName,
            FilePath = filePath,
            ContentType = GetSafeContentType(extension),
            FileSize = file.Length,
            UploadedAt = DateTime.UtcNow
        };

        try
        {
            await _attachmentRepository.CreateAsync(attachment);
        }
        catch
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            throw;
        }

        var savedAttachment = await _attachmentRepository.GetByIdAsync(attachment.Id);

        if (savedAttachment == null)
        {
            await _attachmentRepository.DeleteAsync(attachment);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            throw new InvalidOperationException(
                "Unable to retrieve the uploaded attachment.");
        }

        // 8. Return response DTO
        return new TicketAttachmentResponseDto
        {
            Id = attachment.Id,
            TicketId = attachment.TicketId,
            UploadedById = attachment.UploadedById,
            UploadedByName = savedAttachment.UploadedBy.FullName,
            FileName = attachment.FileName,
            ContentType = attachment.ContentType,
            FileSize = attachment.FileSize,
            UploadedAt = attachment.UploadedAt
        };
    }

    public async Task<bool> TicketExistsAsync(int ticketId)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId);

        return ticket != null;
    }

    public async Task<IEnumerable<TicketAttachmentResponseDto>> GetByTicketIdAsync(int ticketId)
    {
        var attachments = await _attachmentRepository
            .GetByTicketIdAsync(ticketId);

        return attachments.Select(attachment => new TicketAttachmentResponseDto
        {
            Id = attachment.Id,
            TicketId = attachment.TicketId,
            UploadedById = attachment.UploadedById,
            UploadedByName = attachment.UploadedBy.FullName,
            FileName = attachment.FileName,
            ContentType = attachment.ContentType,
            FileSize = attachment.FileSize,
            UploadedAt = attachment.UploadedAt
        }).ToList();
    }

    public async Task<(byte[] FileBytes, string ContentType, string FileName)?> DownloadAsync(int attachmentId)
    {
        var attachment = await _attachmentRepository
            .GetByIdAsync(attachmentId);

        if (attachment == null)
        {
            return null;
        }

        if (!File.Exists(attachment.FilePath))
        {
            throw new FileNotFoundException(
                "Attachment file could not be found.");
        }

        var fileBytes = await File.ReadAllBytesAsync(
            attachment.FilePath);

        return (
            fileBytes,
            attachment.ContentType,
            attachment.FileName
        );
    }

    private static async Task<bool> IsValidFileContentAsync(IFormFile file, string extension)
    {
        var signatures = new Dictionary<string, byte[]>
        {
            [".jpg"] = new byte[] { 0xFF, 0xD8, 0xFF },
            [".jpeg"] = new byte[] { 0xFF, 0xD8, 0xFF },
            [".png"] = new byte[] { 0x89, 0x50, 0x4E, 0x47 },
            [".pdf"] = new byte[] { 0x25, 0x50, 0x44, 0x46 }
        };

        if (!signatures.TryGetValue(extension, out var signature))
        {
            // Text and Office documents need separate validation.
            return false;
        }

        var buffer = new byte[signature.Length];

        await using var stream = file.OpenReadStream();

        var bytesRead = await stream.ReadAsync(buffer.AsMemory());

        return bytesRead == signature.Length &&
               buffer.SequenceEqual(signature);
    }

    private static string GetSafeContentType(string extension)
    {
        return extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".pdf" => "application/pdf",
            _ => "application/octet-stream"
        };
    }
}