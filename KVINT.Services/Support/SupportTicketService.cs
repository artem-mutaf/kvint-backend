using KVINT.Core.DTOs.Support;
using KVINT.Core.Entities;
using KVINT.Core.Enums;
using KVINT.Core.Exceptions;
using KVINT.Services.Auth;

namespace KVINT.Services.Support;

public class SupportTicketService : ISupportTicketService
{
    private readonly IUnitOfWork _unitOfWork;

    public SupportTicketService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<SupportTicketDto>> GetByCustomerIdAsync(int customerId)
    {
        var tickets = await _unitOfWork.SupportTickets.GetByCustomerIdAsync(customerId);
        return tickets.Select(t => MapToDto(t, null));
    }

    public async Task<IEnumerable<SupportTicketDto>> GetAllAsync(TicketStatus? status = null)
    {
        var tickets = status.HasValue
            ? await _unitOfWork.SupportTickets.GetByStatusAsync(status.Value)
            : await _unitOfWork.SupportTickets.GetAllAsync();
        return tickets.Select(t => MapToDto(t, null));
    }

    public async Task<SupportTicketDto?> GetWithMessagesAsync(int ticketId)
    {
        var ticket = await _unitOfWork.SupportTickets.GetWithMessagesAsync(ticketId);
        return ticket == null ? null : MapToDto(ticket, ticket.Messages);
    }

    public async Task<SupportTicketDto> CreateAsync(int customerId, CreateSupportTicketDto dto)
    {
        var ticket = new SupportTicket
        {
            CustomerId = customerId,
            TicketNumber = $"TKT-{DateTime.UtcNow:yyyyMMddHHmmss}",
            Subject = dto.Subject,
            Message = dto.Message,
            Category = dto.Category,
            Priority = dto.Priority,
            Status = TicketStatus.Open,
            CreatedAt = DateTime.UtcNow
        };

        var firstMessage = new SupportMessage
        {
            SenderId = customerId,
            SenderRole = "Customer",
            SenderName = string.Empty,
            Message = dto.Message,
            SentAt = DateTime.UtcNow
        };

        ticket.Messages = new List<SupportMessage> { firstMessage };

        await _unitOfWork.SupportTickets.AddAsync(ticket);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(ticket, ticket.Messages);
    }

    public async Task<SupportMessageDto> AddMessageAsync(int ticketId, int senderId, string senderRole, string senderName, CreateSupportMessageDto dto)
    {
        var ticket = await _unitOfWork.SupportTickets.GetByIdAsync(ticketId);
        if (ticket == null) throw new NotFoundException("Ticket not found");

        var message = new SupportMessage
        {
            TicketId = ticketId,
            SenderId = senderId,
            SenderRole = senderRole,
            SenderName = senderName,
            Message = dto.Message,
            AttachmentUrl = dto.AttachmentUrl,
            SentAt = DateTime.UtcNow
        };

        ticket.Status = TicketStatus.InProgress;
        ticket.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SupportMessages.AddAsync(message);
        _unitOfWork.SupportTickets.Update(ticket);
        await _unitOfWork.SaveChangesAsync();

        return new SupportMessageDto
        {
            Id = message.Id,
            TicketId = message.TicketId,
            SenderId = message.SenderId,
            SenderRole = message.SenderRole,
            SenderName = message.SenderName,
            Message = message.Message,
            AttachmentUrl = message.AttachmentUrl,
            IsRead = message.IsRead,
            SentAt = message.SentAt
        };
    }

    public async Task<bool> CloseAsync(int ticketId, int? satisfactionRating = null, string? comment = null)
    {
        var ticket = await _unitOfWork.SupportTickets.GetByIdAsync(ticketId);
        if (ticket == null) return false;

        ticket.Status = TicketStatus.Closed;
        ticket.ClosedAt = DateTime.UtcNow;
        ticket.UpdatedAt = DateTime.UtcNow;
        ticket.SatisfactionRating = satisfactionRating;
        ticket.SatisfactionComment = comment;

        _unitOfWork.SupportTickets.Update(ticket);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateStatusAsync(int ticketId, TicketStatus status)
    {
        var ticket = await _unitOfWork.SupportTickets.GetByIdAsync(ticketId);
        if (ticket == null) return false;

        ticket.Status = status;
        ticket.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.SupportTickets.Update(ticket);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    private static SupportTicketDto MapToDto(SupportTicket t, IEnumerable<SupportMessage>? messages) => new()
    {
        Id = t.Id,
        TicketNumber = t.TicketNumber,
        CustomerId = t.CustomerId,
        Subject = t.Subject,
        Status = t.Status,
        Priority = t.Priority,
        Category = t.Category,
        SatisfactionRating = t.SatisfactionRating,
        SatisfactionComment = t.SatisfactionComment,
        CreatedAt = t.CreatedAt,
        UpdatedAt = t.UpdatedAt,
        ClosedAt = t.ClosedAt,
        Messages = messages?.Select(m => new SupportMessageDto
        {
            Id = m.Id,
            TicketId = m.TicketId,
            SenderId = m.SenderId,
            SenderRole = m.SenderRole,
            SenderName = m.SenderName,
            Message = m.Message,
            AttachmentUrl = m.AttachmentUrl,
            IsRead = m.IsRead,
            SentAt = m.SentAt
        }).ToList() ?? new()
    };
}
