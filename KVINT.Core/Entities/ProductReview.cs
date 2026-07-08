namespace KVINT.Core.Entities;

public class ProductReview
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public virtual Product Product { get; set; }
    
    public int CustomerId { get; set; }
    public virtual Customer Customer { get; set; }
    
    public int Rating { get; set; }               // 1-5 звезд
    public string? Title { get; set; }            // Заголовок отзыва
    public string Comment { get; set; }           // Текст отзыва
    public string? Pros { get; set; }             // Достоинства
    public string? Cons { get; set; }             // Недостатки
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    // Модерация
    public bool IsVerified { get; set; }          // Покупал ли реально?
    public bool IsApproved { get; set; }          // Одобрен модератором
    public string? ModeratorComment { get; set; } // Комментарий модератора
    
    // Ответ от магазина
    public string? SellerResponse { get; set; }
    public DateTime? SellerResponseDate { get; set; }
}