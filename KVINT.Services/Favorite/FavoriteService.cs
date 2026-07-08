using KVINT.Core.DTOs.Favorite;
using KVINT.Core.Entities;
using KVINT.Core.Exceptions;
using KVINT.Services.Auth;

namespace KVINT.Services.Favorite;

public class FavoriteService : IFavoriteService
{
    private readonly IUnitOfWork _unitOfWork;

    public FavoriteService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<FavoriteDto>> GetByCustomerIdAsync(int customerId)
    {
        var favorites = await _unitOfWork.Favorites.GetByCustomerIdAsync(customerId);
        return favorites.Select(f => MapToDto(f, null));
    }

    public async Task<FavoriteDto?> GetWithItemsAsync(int favoriteId)
    {
        var favorite = await _unitOfWork.Favorites.GetWithItemsAsync(favoriteId);
        return favorite == null ? null : MapToDto(favorite, favorite.Items);
    }

    public async Task<FavoriteDto> CreateAsync(int customerId, CreateFavoriteDto dto)
    {
        var favorite = new Core.Entities.Favorite
        {
            CustomerId = customerId,
            Name = dto.Name,
            IsDefault = dto.IsDefault,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Favorites.AddAsync(favorite);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(favorite, null);
    }

    public async Task<bool> DeleteAsync(int favoriteId)
    {
        var favorite = await _unitOfWork.Favorites.GetByIdAsync(favoriteId);
        if (favorite == null) return false;

        _unitOfWork.Favorites.Remove(favorite);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<FavoriteDto> AddItemAsync(int favoriteId, AddFavoriteItemDto dto)
    {
        var favorite = await _unitOfWork.Favorites.GetWithItemsAsync(favoriteId);
        if (favorite == null) throw new NotFoundException("Favorite list not found");

        if (favorite.Items.Any(i => i.ProductId == dto.ProductId))
            throw new BadRequestException("Product already in favorites");

        var item = new FavoriteItem
        {
            FavoriteId = favoriteId,
            ProductId = dto.ProductId,
            Note = dto.Note,
            AddedAt = DateTime.UtcNow
        };

        favorite.Items.Add(item);
        _unitOfWork.Favorites.Update(favorite);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(favorite, favorite.Items);
    }

    public async Task<bool> RemoveItemAsync(int favoriteId, int productId)
    {
        var favorite = await _unitOfWork.Favorites.GetWithItemsAsync(favoriteId);
        if (favorite == null) return false;

        var item = favorite.Items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null) return false;

        favorite.Items.Remove(item);
        _unitOfWork.Favorites.Update(favorite);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<ToggleFavoriteResultDto> ToggleAsync(int customerId, int productId)
    {
        var favorite = await _unitOfWork.Favorites.GetDefaultAsync(customerId);
        if (favorite == null)
        {
            favorite = new Core.Entities.Favorite
            {
                CustomerId = customerId,
                Name = "Избранное",
                IsDefault = true,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Favorites.AddAsync(favorite);
            await _unitOfWork.SaveChangesAsync();
        }

        var withItems = await _unitOfWork.Favorites.GetWithItemsAsync(favorite.Id);
        var existing = withItems!.Items.FirstOrDefault(i => i.ProductId == productId);
        bool isFavorited;

        if (existing != null)
        {
            withItems.Items.Remove(existing);
            isFavorited = false;
        }
        else
        {
            withItems.Items.Add(new Core.Entities.FavoriteItem
            {
                FavoriteId = withItems.Id,
                ProductId = productId,
                AddedAt = DateTime.UtcNow
            });
            isFavorited = true;
        }

        _unitOfWork.Favorites.Update(withItems);
        await _unitOfWork.SaveChangesAsync();
        return new ToggleFavoriteResultDto { ProductId = productId, IsFavorited = isFavorited };
    }

    public async Task<int[]> GetFavoriteProductIdsAsync(int customerId)
    {
        var favorite = await _unitOfWork.Favorites.GetDefaultWithItemsAsync(customerId);
        return favorite?.Items.Select(i => i.ProductId).ToArray() ?? Array.Empty<int>();
    }

    private static FavoriteDto MapToDto(Core.Entities.Favorite f, IEnumerable<FavoriteItem>? items) => new()
    {
        Id = f.Id,
        CustomerId = f.CustomerId,
        Name = f.Name,
        IsDefault = f.IsDefault,
        CreatedAt = f.CreatedAt,
        Items = items?.Select(i => new FavoriteItemDto
        {
            Id = i.Id,
            ProductId = i.ProductId,
            ProductName = i.Product?.Name ?? string.Empty,
            ProductImageUrl = i.Product?.MainImageUrl,
            ProductPrice = i.Product?.Price ?? 0,
            Note = i.Note,
            AddedAt = i.AddedAt
        }).ToList() ?? new()
    };
}
