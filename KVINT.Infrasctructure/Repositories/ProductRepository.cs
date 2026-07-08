using KVINT.Core.DTOs.Product;
using KVINT.Core.Entities;
using KVINT.Infrasctructure.Data;
using KVINT.Services.Auth.Repositories;
using Microsoft.EntityFrameworkCore;

namespace KVINT.Infrasctructure.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context)
    {
    }

    public override async Task<Product?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(p => p.Variants.OrderBy(v => v.DisplayOrder))
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Product>> GetByCategoryIdAsync(int categoryId)
    {
        return await _dbSet
            .Where(p => p.CategoryId == categoryId && p.IsActive)
            .OrderBy(p => p.DisplayOrder)
            .ThenByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetFeaturedAsync(int count = 8)
    {
        return await _dbSet
            .Where(p => p.IsActive && p.IsRecommended)
            .OrderBy(p => p.DisplayOrder)
            .ThenByDescending(p => p.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetNewProductsAsync(int count = 8)
    {
        return await _dbSet
            .Where(p => p.IsActive && p.IsNew)
            .OrderByDescending(p => p.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllAsync();

        return await _dbSet
            .Where(p => p.IsActive &&
                        (p.Name.Contains(searchTerm) ||
                         p.Description.Contains(searchTerm) ||
                         p.Type.Contains(searchTerm)))
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> IsSlugUniqueAsync(string slug, int? excludeId = null)
    {
        return !await _dbSet.AnyAsync(p =>
            p.Slug == slug &&
            p.IsActive &&
            (excludeId == null || p.Id != excludeId));
    }

    public async Task<(IEnumerable<Product> Items, int TotalCount)> GetFilteredAsync(ProductFilterDto filter)
    {
        var query = _dbSet.Where(p => p.IsActive).AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Q))
        {
            var q = filter.Q.ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(q) ||
                p.Description.ToLower().Contains(q) ||
                p.Type.ToLower().Contains(q) ||
                (p.GrapeVariety != null && p.GrapeVariety.ToLower().Contains(q)) ||
                (p.KvintSeries != null && p.KvintSeries.ToLower().Contains(q)));
        }

        if (filter.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == filter.CategoryId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Type))
            query = query.Where(p => p.Type.ToLower() == filter.Type.ToLower());

        if (!string.IsNullOrWhiteSpace(filter.KvintSeries))
            query = query.Where(p => p.KvintSeries != null && p.KvintSeries.ToLower() == filter.KvintSeries.ToLower());

        if (!string.IsNullOrWhiteSpace(filter.GrapeVariety))
            query = query.Where(p => p.GrapeVariety != null && p.GrapeVariety.ToLower().Contains(filter.GrapeVariety.ToLower()));

        if (filter.MinPrice.HasValue)
            query = query.Where(p => p.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= filter.MaxPrice.Value);

        if (filter.MinYear.HasValue)
            query = query.Where(p => p.Year >= filter.MinYear.Value);

        if (filter.MaxYear.HasValue)
            query = query.Where(p => p.Year <= filter.MaxYear.Value);

        if (filter.IsNew.HasValue)
            query = query.Where(p => p.IsNew == filter.IsNew.Value);

        if (filter.IsRecommended.HasValue)
            query = query.Where(p => p.IsRecommended == filter.IsRecommended.Value);

        if (filter.InStockOnly == true)
            query = query.Where(p => p.StockQuantity > 0);

        var totalCount = await query.CountAsync();

        query = filter.SortBy switch
        {
            "price_asc"  => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            "rating"     => query.OrderByDescending(p => p.AverageRating),
            "name"       => query.OrderBy(p => p.Name),
            _            => query.OrderByDescending(p => p.CreatedAt)
        };

        var pageSize = Math.Clamp(filter.PageSize, 1, 100);
        var page = Math.Max(filter.Page, 1);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return (items, totalCount);
    }
}