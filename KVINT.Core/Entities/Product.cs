namespace KVINT.Core.Entities;

public class Product
{
     public int Id { get; set; }
    
    // Основная информация
    public string Name { get; set; }              // "Tiraspol White"
    public string? Slug { get; set; }             // "tiraspol-white" для SEO
    public string Description { get; set; }       // Полное описание
    public string? ShortDescription { get; set; } // Краткое описание для карточки
    
    // Характеристики для алкоголя
    public string Type { get; set; }              // "Вино", "Коньяк", "Бренди", "Вермут"
    public string? GrapeVariety { get; set; }     // Сорт винограда
    public int? Year { get; set; }                // Год урожая
    public decimal? AlcoholPercentage { get; set; } // Крепость (12.5)
    public string? Volume { get; set; }           // "0.75L", "0.5L"
    public string? Aging { get; set; }            // Выдержка: "3 years", "5 years"
    public string? Award { get; set; }            // Награды (золотая медаль и т.д.)
    
    // Цена и наличие
    public decimal Price { get; set; }
    public decimal? OldPrice { get; set; }        // Старая цена для скидок
    public int StockQuantity { get; set; }        // Количество на складе
    public bool IsInStock { get; set; } = true;   // В наличии?
    
    // Категория
    public int CategoryId { get; set; }
    public virtual Category Category { get; set; }
    
    // Бренд - у вас нет, так как только Kvint (правильно)
    // Можно добавить поле KvintSeries (серия Kvint)
    public string? KvintSeries { get; set; }      // "Exclusive", "Collection", "Classic"
    
    // Визуальное
    public string? MainImageUrl { get; set; }     // Главное фото
    
    // Статус
    public bool IsActive { get; set; } = true;
    public bool IsNew { get; set; }               // Новинка
    public bool IsRecommended { get; set; }       // Рекомендуем
    public int DisplayOrder { get; set; }         // Порядок отображения
    
    // Рейтинг (вычисляемое поле, но можно хранить для оптимизации)
    public double AverageRating { get; set; }
    public int ReviewsCount { get; set; }
    
    // Дата создания
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public virtual ICollection<ProductImage> Images { get; set; }
    public virtual ICollection<ProductReview> Reviews { get; set; }
    public virtual ICollection<CartItem> CartItems { get; set; }
    public virtual ICollection<OrderItem> OrderItems { get; set; }
    public virtual ICollection<FavoriteItem> FavoriteItems { get; set; }
    public virtual ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
}