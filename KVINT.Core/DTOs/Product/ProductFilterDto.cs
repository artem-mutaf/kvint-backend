namespace KVINT.Core.DTOs.Product;

public class ProductFilterDto
{
    public string? Q { get; set; }              // Поиск по названию / описанию / типу

    public int? CategoryId { get; set; }
    public string? Type { get; set; }           // "Красное", "Белое", "Коньяк" и т.д.
    public string? KvintSeries { get; set; }
    public string? GrapeVariety { get; set; }

    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    public int? MinYear { get; set; }
    public int? MaxYear { get; set; }

    public bool? IsNew { get; set; }
    public bool? IsRecommended { get; set; }
    public bool? InStockOnly { get; set; }

    // Сортировка: price_asc | price_desc | rating | newest | name
    public string SortBy { get; set; } = "newest";

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
