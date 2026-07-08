using KVINT.Core.DTOs.CartItem;
using KVINT.Core.Entities;
using KVINT.Core.Enums;
using KVINT.Core.Exceptions;
using KVINT.Services.Auth;

namespace KVINT.Services.Cart;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;

    public CartService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CartDto> GetOrCreateCartAsync(int customerId)
    {
        var cart = await _unitOfWork.Carts.GetActiveCartByCustomerIdAsync(customerId);
        if (cart == null)
        {
            cart = new Core.Entities.Cart
            {
                CustomerId = customerId,
                Status = CartStatus.Active,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Carts.AddAsync(cart);
            await _unitOfWork.SaveChangesAsync();
        }
        return await MapToDto(cart);
    }

    public async Task<CartDto> GetCartAsync(int customerId)
    {
        var cart = await _unitOfWork.Carts.GetActiveCartByCustomerIdAsync(customerId);
        return cart != null ? await MapToDto(cart) : new CartDto { CustomerId = customerId };
    }

    public async Task<CartDto> AddItemAsync(int customerId, AddToCartDto dto)
    {
        var cart = await GetOrCreateCartAsync(customerId);

        // Ищем существующую позицию с тем же продуктом И тем же вариантом
        var existingItem = await _unitOfWork.CartItems.GetByCartAndProductAsync(cart.Id, dto.ProductId, dto.VariantId);

        if (existingItem != null)
        {
            existingItem.Quantity += dto.Quantity;
            _unitOfWork.CartItems.Update(existingItem);
        }
        else
        {
            var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
            if (product == null) throw new NotFoundException("Product not found");

            decimal unitPrice = product.Price;
            string? volume = null;

            if (dto.VariantId.HasValue)
            {
                var variant = product.Variants.FirstOrDefault(v => v.Id == dto.VariantId.Value);
                if (variant != null)
                {
                    unitPrice = variant.Price;
                    volume = variant.Volume;
                }
            }

            var cartItem = new CartItem
            {
                CartId = cart.Id,
                ProductId = dto.ProductId,
                VariantId = dto.VariantId,
                Volume = volume,
                Quantity = dto.Quantity,
                UnitPrice = unitPrice
            };

            await _unitOfWork.CartItems.AddAsync(cartItem);
        }

        await _unitOfWork.SaveChangesAsync();
        return await GetCartAsync(customerId);
    }

    public async Task<CartDto> UpdateItemQuantityAsync(int customerId, int cartItemId, int quantity)
    {
        var cart = await _unitOfWork.Carts.GetActiveCartByCustomerIdAsync(customerId);
        if (cart == null) throw new NotFoundException("Cart not found");

        var item = await _unitOfWork.CartItems.GetByIdAsync(cartItemId);
        if (item == null || item.CartId != cart.Id) throw new NotFoundException("Item not found");

        if (quantity <= 0)
            _unitOfWork.CartItems.Remove(item);
        else
        {
            item.Quantity = quantity;
            _unitOfWork.CartItems.Update(item);
        }

        await _unitOfWork.SaveChangesAsync();
        return await GetCartAsync(customerId);
    }

    public async Task<bool> RemoveItemAsync(int customerId, int cartItemId)
    {
        var cart = await _unitOfWork.Carts.GetActiveCartByCustomerIdAsync(customerId);
        if (cart == null) return false;

        var item = await _unitOfWork.CartItems.GetByIdAsync(cartItemId);
        if (item == null || item.CartId != cart.Id) return false;

        _unitOfWork.CartItems.Remove(item);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task ClearCartAsync(int customerId)
    {
        var cart = await _unitOfWork.Carts.GetActiveCartByCustomerIdAsync(customerId);
        if (cart == null) return;

        var items = await _unitOfWork.CartItems.GetByCartIdAsync(cart.Id);
        foreach (var item in items)
            _unitOfWork.CartItems.Remove(item);

        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<CartDto> MapToDto(Core.Entities.Cart cart)
    {
        var items = await _unitOfWork.CartItems.GetByCartIdAsync(cart.Id);

        return new CartDto
        {
            Id = cart.Id,
            CustomerId = cart.CustomerId,
            Status = cart.Status,
            CreatedAt = cart.CreatedAt,
            UpdatedAt = cart.UpdatedAt,
            Items = items.Select(i => new CartItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                VariantId = i.VariantId,
                ProductName = i.Product?.Name ?? "Unknown",
                Volume = i.Volume,
                ProductImageUrl = i.Product?.MainImageUrl,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.UnitPrice * i.Quantity
            }).ToList()
        };
    }
}
