namespace KVINT.Core.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }              // "Вино", "Коньяк"
    public string? Slug { get; set; }             // "vino", "konyak"
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }         // Иконка категории
    
    // Иерархия категорий
    public int? ParentCategoryId { get; set; }    // Для подкатегорий
    public virtual Category ParentCategory { get; set; }
    
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public virtual ICollection<Category> SubCategories { get; set; }
    public virtual ICollection<Product> Products { get; set; }
}