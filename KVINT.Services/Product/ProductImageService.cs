using KVINT.Core.DTOs.Product;
using KVINT.Core.Entities;
using KVINT.Services.Auth;

namespace KVINT.Services.Product;

public class ProductImageService : IProductImageService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductImageService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ProductImageDto>> GetImagesByProductIdAsync(int productId)
    {
        var images = await _unitOfWork.ProductImages.GetByProductIdAsync(productId);
        return images.Select(MapToDto);
    }

    public async Task<ProductImageDto?> GetByIdAsync(int id)
    {
        var image = await _unitOfWork.ProductImages.GetByIdAsync(id);
        return image == null ? null : MapToDto(image);
    }

    public async Task<ProductImageDto> AddImageAsync(int productId, ProductImageDto dto)
    {
        var image = new ProductImage
        {
            ProductId = productId,
            ImageUrl = dto.ImageUrl,
            AltText = dto.AltText,
            DisplayOrder = dto.DisplayOrder,
            IsMain = dto.IsMain,
            FileSize = dto.FileSize,
            FileName = dto.FileName
        };

        await _unitOfWork.ProductImages.AddAsync(image);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(image);
    }

    public async Task<bool> DeleteImageAsync(int imageId)
    {
        var image = await _unitOfWork.ProductImages.GetByIdAsync(imageId);
        if (image == null) return false;

        _unitOfWork.ProductImages.Remove(image);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SetMainImageAsync(int productId, int imageId)
    {
        // Снимаем главное со всех изображений продукта
        var images = await _unitOfWork.ProductImages.GetByProductIdAsync(productId);
        foreach (var img in images)
        {
            img.IsMain = img.Id == imageId;
            _unitOfWork.ProductImages.Update(img);
        }

        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    private static ProductImageDto MapToDto(ProductImage image)
    {
        return new ProductImageDto
        {
            Id = image.Id,
            ProductId = image.ProductId,
            ImageUrl = image.ImageUrl,
            AltText = image.AltText,
            DisplayOrder = image.DisplayOrder,
            IsMain = image.IsMain,
            FileSize = image.FileSize,
            FileName = image.FileName
        };
    }
}