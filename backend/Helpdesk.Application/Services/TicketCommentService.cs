
using Helpdesk.Application.DTOs.TicketComments;
using Helpdesk.Application.Interfaces;
using Helpdesk.Domain.Entities;

namespace Helpdesk.Application.Services;

public class TicketCommentService : ITicketCommentService
{
    private readonly ITicketCommentRepository _commentRepository;
    private readonly ITicketRepository _ticketRepository;

    public TicketCommentService(
        ITicketCommentRepository commentRepository,
        ITicketRepository ticketRepository)
    {
        _commentRepository = commentRepository;
        _ticketRepository = ticketRepository;
    }

    public async Task<List<TicketCommentResponseDto>> GetByTicketIdAsync(int ticketId, int userId, string userRole)
    {
        var ticket = await GetAuthorizedTicketAsync(ticketId, userId, userRole);

        var comments = await _commentRepository
            .GetByTicketIdAsync(ticket.Id);

        return comments.Select(MapToResponseDto).ToList();
    }

    public async Task<TicketCommentResponseDto> AddAsync(int ticketId, CreateTicketCommentDto request, int userId, string userRole)
    {
        var ticket = await GetAuthorizedTicketAsync(ticketId, userId, userRole);

        if (string.IsNullOrWhiteSpace(request.Comment))
        {
            throw new ArgumentException("Comment cannot be empty.");
        }

        var comment = new TicketComment
        {
            TicketId = ticket.Id,
            UserId = userId,
            Content = request.Comment.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _commentRepository.AddAsync(comment);

        var comments = await _commentRepository
            .GetByTicketIdAsync(ticket.Id);

        var savedComment = comments.FirstOrDefault(
            c => c.Id == comment.Id);

        if (savedComment == null)
        {
            throw new InvalidOperationException(
                "Comment could not be retrieved after creation.");
        }

        return MapToResponseDto(savedComment);
    }

    private async Task<Ticket> GetAuthorizedTicketAsync(int ticketId, int userId, string userRole)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId);

        if (ticket == null)
        {
            throw new KeyNotFoundException("Ticket not found.");
        }

        var isAuthorized = userRole switch
        {
            "Customer" => ticket.CreatedById == userId,
            "Agent" => ticket.AssignedToId == userId,
            "Manager" => true,
            "Admin" => true,
            _ => false
        };

        if (!isAuthorized)
        {
            throw new UnauthorizedAccessException(
                "You are not authorized to access comments on this ticket.");
        }

        return ticket;
    }

    private static TicketCommentResponseDto MapToResponseDto(TicketComment comment)
    {
        return new TicketCommentResponseDto
        {
            Id = comment.Id,
            TicketId = comment.TicketId,
            UserId = comment.UserId,
            UserName = comment.User.FullName,
            Comment = comment.Content,
            CreatedAt = comment.CreatedAt
        };
    }
}
