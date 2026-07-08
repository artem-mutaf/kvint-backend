using KVINT.Core.DTOs.Common;
using KVINT.Core.DTOs.Product;
using KVINT.Core.Entities;
using KVINT.Core.Exceptions;
using KVINT.Services.Auth;

namespace KVINT.Services.Product;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ProductDto>> GetAllAsync(bool includeInactive = false)
    {
        var products = await _unitOfWork.Products.GetAllAsync();

        if (!includeInactive)
            products = products.Where(p => p.IsActive);

        return products.Select(MapToDto);
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        return product == null ? null : MapToDto(product);
    }

    public async Task<ProductDto?> GetBySlugAsync(string slug)
    {
        var product = await _unitOfWork.Products.GetAllAsync(); // Можно улучшить позже
        var found = product.FirstOrDefault(p => p.Slug == slug && p.IsActive);
        return found == null ? null : MapToDto(found);
    }

    public async Task<IEnumerable<ProductDto>> GetByCategoryIdAsync(int categoryId)
    {
        var products = await _unitOfWork.Products.GetByCategoryIdAsync(categoryId);
        return products.Select(MapToDto);
    }

    public async Task<IEnumerable<ProductDto>> GetFeaturedAsync(int count = 8)
    {
        var products = await _unitOfWork.Products.GetFeaturedAsync(count);
        return products.Select(MapToDto);
    }

    public async Task<IEnumerable<ProductDto>> GetNewAsync(int count = 8)
    {
        var products = await _unitOfWork.Products.GetNewProductsAsync(count);
        return products.Select(MapToDto);
    }

    public async Task<IEnumerable<ProductDto>> SearchAsync(string q)
    {
        var products = await _unitOfWork.Products.SearchAsync(q);
        return products.Select(MapToDto);
    }

    public async Task<PagedResultDto<ProductDto>> GetFilteredAsync(ProductFilterDto filter)
    {
        var (items, totalCount) = await _unitOfWork.Products.GetFilteredAsync(filter);
        return new PagedResultDto<ProductDto>
        {
            Items = items.Select(MapToDto),
            TotalCount = totalCount,
            Page = Math.Max(filter.Page, 1),
            PageSize = Math.Clamp(filter.PageSize, 1, 100)
        };
    }

    public async Task<ProductDto> CreateAsync(ProductCreateDto dto)
    {
        var product = new Core.Entities.Product
        {
            Name = dto.Name,
            Slug = dto.Slug?.ToLower().Trim() ?? dto.Name.ToLower().Replace(" ", "-"),
            Description = dto.Description,
            ShortDescription = dto.ShortDescription,
            Type = dto.Type,
            GrapeVariety = dto.GrapeVariety,
            Year = dto.Year,
            AlcoholPercentage = dto.AlcoholPercentage,
            Volume = dto.Volume,
            Aging = dto.Aging,
            Price = dto.Price,
            OldPrice = dto.OldPrice,
            StockQuantity = dto.StockQuantity,
            CategoryId = dto.CategoryId,
            KvintSeries = dto.KvintSeries,
            MainImageUrl = dto.MainImageUrl,
            IsNew = dto.IsNew,
            IsRecommended = dto.IsRecommended,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(product);
    }

    public async Task<ProductDto> UpdateAsync(int id, ProductCreateDto dto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null) throw new NotFoundException("Product not found");

        product.Name = dto.Name;
        product.Slug = dto.Slug?.ToLower().Trim() ?? dto.Name.ToLower().Replace(" ", "-");
        product.Description = dto.Description;
        product.ShortDescription = dto.ShortDescription;
        product.Type = dto.Type;
        product.GrapeVariety = dto.GrapeVariety;
        product.Year = dto.Year;
        product.AlcoholPercentage = dto.AlcoholPercentage;
        product.Volume = dto.Volume;
        product.Aging = dto.Aging;
        product.Price = dto.Price;
        product.OldPrice = dto.OldPrice;
        product.StockQuantity = dto.StockQuantity;
        product.CategoryId = dto.CategoryId;
        product.KvintSeries = dto.KvintSeries;
        product.MainImageUrl = dto.MainImageUrl;
        product.IsNew = dto.IsNew;
        product.IsRecommended = dto.IsRecommended;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(product);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null) return false;

        _unitOfWork.Products.Remove(product);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleActiveAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null) return false;

        product.IsActive = !product.IsActive;
        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    private static ProductDto MapToDto(Core.Entities.Product p)
    {
        return new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Slug = p.Slug,
            Description = p.Description,
            ShortDescription = p.ShortDescription,
            Type = p.Type,
            GrapeVariety = p.GrapeVariety,
            Year = p.Year,
            AlcoholPercentage = p.AlcoholPercentage,
            Volume = p.Volume,
            Aging = p.Aging,
            Price = p.Price,
            OldPrice = p.OldPrice,
            StockQuantity = p.StockQuantity,
            IsInStock = p.StockQuantity > 0,
            CategoryId = p.CategoryId,
            KvintSeries = p.KvintSeries,
            MainImageUrl = p.MainImageUrl,
            IsActive = p.IsActive,
            IsNew = p.IsNew,
            IsRecommended = p.IsRecommended,
            AverageRating = p.AverageRating,
            ReviewsCount = p.ReviewsCount,
            CreatedAt = p.CreatedAt,
            Variants = p.Variants
                .OrderBy(v => v.DisplayOrder)
                .Select(v => new ProductVariantDto
                {
                    Id = v.Id,
                    Volume = v.Volume,
                    ImageUrl = v.ImageUrl,
                    Price = v.Price,
                    OldPrice = v.OldPrice,
                    StockQuantity = v.StockQuantity,
                    IsAvailable = v.IsAvailable,
                    DisplayOrder = v.DisplayOrder,
                }).ToList()
        };
    }
}