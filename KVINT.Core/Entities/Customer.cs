using Microsoft.AspNetCore.Identity;

namespace KVINT.Core.Entities;
public class Customer : IdentityUser<int>
{
    // Личные данные
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string? Patronymic { get; set; }  // Отчество (может быть null)
    public DateTime? BirthDate { get; set; }  // Дата рождения (для акций 18+)
    
    // Фото/аватар
    public string? AvatarUrl { get; set; }
    
    // Системные поля
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginDate { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsSubscribedToNewsletter { get; set; }  // Подписка на рассылку
    
    // Navigation properties
    public virtual ICollection<CustomerAddress> Addresses { get; set; }
    public virtual ICollection<Order> Orders { get; set; }
    public virtual ICollection<Cart> Carts { get; set; }  // У пользователя может быть несколько корзин? Обычно одна активная
    public virtual ICollection<Favorite> Favorites { get; set; }
    public virtual ICollection<ProductReview> Reviews { get; set; }
    public virtual ICollection<SupportTicket> SupportTickets { get; set; }
    public virtual ICollection<Notification> Notifications { get; set; }
}