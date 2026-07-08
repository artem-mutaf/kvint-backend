using KVINT.Core.DTOs.Product;
using KVINT.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KVINT.API.Controllers;

[Route("api/products/{productId}/images")]
[ApiController]
public class ProductImageController : ControllerBase
{
    private readonly IProductImageService _productImageService;

    public ProductImageController(IProductImageService productImageService)
    {
        _productImageService = productImageService;
    }

    // GET: api/products/5/images
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductImageDto>>> GetImages(int productId)
    {
        var images = await _productImageService.GetImagesByProductIdAsync(productId);
        return Ok(images);
    }

    // POST: api/products/5/images
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductImageDto>> AddImage(int productId, [FromBody] ProductImageDto dto)
    {
        var image = await _productImageService.AddImageAsync(productId, dto);
        return CreatedAtAction(nameof(GetImages), new { productId }, image);
    }

    // DELETE: api/products/5/images/3
    [HttpDelete("{imageId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteImage(int productId, int imageId)
    {
        var success = await _productImageService.DeleteImageAsync(imageId);
        return success ? NoContent() : NotFound();
    }

    // PUT: api/products/5/images/3/main
    [HttpPut("{imageId}/main")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SetMainImage(int productId, int imageId)
    {
        var success = await _productImageService.SetMainImageAsync(productId, imageId);
        return success ? Ok() : NotFound();
    }
}