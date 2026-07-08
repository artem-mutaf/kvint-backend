using KVINT.Core.DTOs.Common;
using KVINT.Core.DTOs.Product;
using KVINT.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KVINT.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    // GET: api/product
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll([FromQuery] bool includeInactive = false)
    {
        var products = await _productService.GetAllAsync(includeInactive);
        return Ok(products);
    }

    // GET: api/product/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        return product != null ? Ok(product) : NotFound();
    }

    // GET: api/product/slug/tiraspol-white
    [HttpGet("slug/{slug}")]
    public async Task<ActionResult<ProductDto>> GetBySlug(string slug)
    {
        var product = await _productService.GetBySlugAsync(slug);
        return product != null ? Ok(product) : NotFound();
    }

    // GET: api/product/category/3
    [HttpGet("category/{categoryId}")]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetByCategory(int categoryId)
    {
        var products = await _productService.GetByCategoryIdAsync(categoryId);
        return Ok(products);
    }

    // GET: api/product/featured
    [HttpGet("featured")]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetFeatured([FromQuery] int count = 8)
    {
        var products = await _productService.GetFeaturedAsync(count);
        return Ok(products);
    }

    // GET: api/product/new
    [HttpGet("new")]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetNew([FromQuery] int count = 8)
    {
        var products = await _productService.GetNewAsync(count);
        return Ok(products);
    }

    // GET: api/product/search?q=каберне
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<ProductDto>>> Search([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q))
            return BadRequest("Search query is required");

        var products = await _productService.SearchAsync(q);
        return Ok(products);
    }

    // GET: api/product/filter?categoryId=1&minPrice=100&maxPrice=500&sortBy=price_asc&page=1&pageSize=20
    [HttpGet("filter")]
    public async Task<ActionResult<PagedResultDto<ProductDto>>> Filter([FromQuery] ProductFilterDto filter)
    {
        var result = await _productService.GetFilteredAsync(filter);
        return Ok(result);
    }

    // POST: api/product
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductDto>> Create([FromBody] ProductCreateDto dto)
    {
        var createdProduct = await _productService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = createdProduct.Id }, createdProduct);
    }

    // PUT: api/product/5
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductDto>> Update(int id, [FromBody] ProductCreateDto dto)
    {
        var updatedProduct = await _productService.UpdateAsync(id, dto);
        return Ok(updatedProduct);
    }

    // DELETE: api/product/5
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _productService.DeleteAsync(id);
        return success ? NoContent() : NotFound();
    }

    // PATCH: api/product/5/toggle
    [HttpPatch("{id}/toggle")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var success = await _productService.ToggleActiveAsync(id);
        return success ? Ok(new { success = true }) : NotFound();
    }
}