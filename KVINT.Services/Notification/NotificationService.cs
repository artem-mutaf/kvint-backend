using KVINT.Core.DTOs.Notification;
using KVINT.Core.Enums;
using KVINT.Services.Auth;

namespace KVINT.Services.Notification;

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;

    public NotificationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<NotificationDto>> GetByCustomerIdAsync(int customerId)
    {
        var notifications = await _unitOfWork.Notifications.GetByCustomerIdAsync(customerId);
        return notifications.Select(MapToDto);
    }

    public async Task<int> GetUnreadCountAsync(int customerId)
    {
        return await _unitOfWork.Notifications.GetUnreadCountAsync(customerId);
    }

    public async Task<NotificationDto> CreateAsync(int customerId, string title, string message, NotificationType type,
        string? link = null, int? relatedEntityId = null, string? relatedEntityType = null)
    {
        var notification = new Core.Entities.Notification
        {
            CustomerId = customerId,
            Title = title,
            Message = message,
            Type = type,
            Link = link,
            RelatedEntityId = relatedEntityId,
            RelatedEntityType = relatedEntityType,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Notifications.AddAsync(notification);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(notification);
    }

    public async Task<bool> MarkAsReadAsync(int notificationId)
    {
        var notification = await _unitOfWork.Notifications.GetByIdAsync(notificationId);
        if (notification == null) return false;

        notification.IsRead = true;
        notification.ReadAt = DateTime.UtcNow;
        _unitOfWork.Notifications.Update(notification);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task MarkAllAsReadAsync(int customerId)
    {
        await _unitOfWork.Notifications.MarkAllAsReadAsync(customerId);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int notificationId)
    {
        var notification = await _unitOfWork.Notifications.GetByIdAsync(notificationId);
        if (notification == null) return false;

        _unitOfWork.Notifications.Remove(notification);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    private static NotificationDto MapToDto(Core.Entities.Notification n) => new()
    {
        Id = n.Id,
        CustomerId = n.CustomerId,
        Title = n.Title,
        Message = n.Message,
        Body = n.Body,
        Type = n.Type,
        Link = n.Link,
        RelatedEntityId = n.RelatedEntityId,
        RelatedEntityType = n.RelatedEntityType,
        IsRead = n.IsRead,
        ReadAt = n.ReadAt,
        CreatedAt = n.CreatedAt
    };
}
