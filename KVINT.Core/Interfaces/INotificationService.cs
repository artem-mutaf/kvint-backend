using KVINT.Core.DTOs.Notification;
using KVINT.Core.Enums;

namespace KVINT.Services.Auth;

public interface INotificationService
{
    Task<IEnumerable<NotificationDto>> GetByCustomerIdAsync(int customerId);
    Task<int> GetUnreadCountAsync(int customerId);
    Task<NotificationDto> CreateAsync(int customerId, string title, string message, NotificationType type, string? link = null, int? relatedEntityId = null, string? relatedEntityType = null);
    Task<bool> MarkAsReadAsync(int notificationId);
    Task MarkAllAsReadAsync(int customerId);
    Task<bool> DeleteAsync(int notificationId);
}
