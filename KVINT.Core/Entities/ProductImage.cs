namespace KVINT.Core.Entities;

public class ProductImage
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public virtual Product Product { get; set; }
    
    public string ImageUrl { get; set; }          // Путь к файлу
    public string? AltText { get; set; }          // Альтернативный текст для SEO
    public int DisplayOrder { get; set; }         // Порядок показа
    public bool IsMain { get; set; }              // Главное изображение?
    
    // Информация о файле
    public long? FileSize { get; set; }           // Размер в байтах
    public string? FileName { get; set; }         // Оригинальное имя файла
}