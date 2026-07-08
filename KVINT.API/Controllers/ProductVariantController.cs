using KVINT.Core.DTOs.Product;
using KVINT.Core.Entities;
using KVINT.Infrasctructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KVINT.API.Controllers;

[ApiController]
[Route("api/product/{productId:int}/variants")]
public class ProductVariantController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ProductVariantController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET api/product/5/variants
    [HttpGet]
    public async Task<IActionResult> GetAll(int productId)
    {
        var variants = await _context.ProductVariants
            .Where(v => v.ProductId == productId)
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
            })
            .ToListAsync();

        return Ok(variants);
    }

    // POST api/product/5/variants
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(int productId, [FromBody] ProductVariantCreateDto dto)
    {
        var exists = await _context.Products.AnyAsync(p => p.Id == productId);
        if (!exists) return NotFound("Product not found");

        var variant = new ProductVariant
        {
            ProductId = productId,
            Volume = dto.Volume,
            ImageUrl = dto.ImageUrl,
            Price = dto.Price,
            OldPrice = dto.OldPrice,
            StockQuantity = dto.StockQuantity,
            IsAvailable = dto.IsAvailable,
            DisplayOrder = dto.DisplayOrder,
        };

        _context.ProductVariants.Add(variant);
        await _context.SaveChangesAsync();

        return Ok(new ProductVariantDto
        {
            Id = variant.Id,
            Volume = variant.Volume,
            ImageUrl = variant.ImageUrl,
            Price = variant.Price,
            OldPrice = variant.OldPrice,
            StockQuantity = variant.StockQuantity,
            IsAvailable = variant.IsAvailable,
            DisplayOrder = variant.DisplayOrder,
        });
    }

    // PUT api/product/5/variants/3
    [HttpPut("{variantId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int productId, int variantId, [FromBody] ProductVariantCreateDto dto)
    {
        var variant = await _context.ProductVariants
            .FirstOrDefaultAsync(v => v.Id == variantId && v.ProductId == productId);

        if (variant == null) return NotFound();

        variant.Volume = dto.Volume;
        variant.ImageUrl = dto.ImageUrl;
        variant.Price = dto.Price;
        variant.OldPrice = dto.OldPrice;
        variant.StockQuantity = dto.StockQuantity;
        variant.IsAvailable = dto.IsAvailable;
        variant.DisplayOrder = dto.DisplayOrder;

        await _context.SaveChangesAsync();

        return Ok(new ProductVariantDto
        {
            Id = variant.Id,
            Volume = variant.Volume,
            ImageUrl = variant.ImageUrl,
            Price = variant.Price,
            OldPrice = variant.OldPrice,
            StockQuantity = variant.StockQuantity,
            IsAvailable = variant.IsAvailable,
            DisplayOrder = variant.DisplayOrder,
        });
    }

    // DELETE api/product/5/variants/3
    [HttpDelete("{variantId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int productId, int variantId)
    {
        var variant = await _context.ProductVariants
            .FirstOrDefaultAsync(v => v.Id == variantId && v.ProductId == productId);

        if (variant == null) return NotFound();

        _context.ProductVariants.Remove(variant);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
