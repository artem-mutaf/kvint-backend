using System.Security.Claims;
using KVINT.Core.DTOs.Review;
using KVINT.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KVINT.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductReviewController : ControllerBase
{
    private readonly IProductReviewService _reviewService;

    public ProductReviewController(IProductReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    private int GetCustomerId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET: api/productreview/product/5
    [HttpGet("product/{productId}")]
    public async Task<ActionResult<IEnumerable<ProductReviewDto>>> GetByProduct(int productId, [FromQuery] bool approvedOnly = true)
    {
        var reviews = await _reviewService.GetByProductIdAsync(productId, approvedOnly);
        return Ok(reviews);
    }

    // GET: api/productreview/my
    [HttpGet("my")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<ProductReviewDto>>> GetMine()
    {
        var reviews = await _reviewService.GetByCustomerIdAsync(GetCustomerId());
        return Ok(reviews);
    }

    // POST: api/productreview
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ProductReviewDto>> Create([FromBody] CreateProductReviewDto dto)
    {
        var created = await _reviewService.CreateAsync(GetCustomerId(), dto);
        return Ok(created);
    }

    // PATCH: api/productreview/5/approve
    [HttpPatch("{id}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Approve(int id)
    {
        var success = await _reviewService.ApproveAsync(id);
        return success ? Ok(new { success = true }) : NotFound();
    }

    // DELETE: api/productreview/5
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _reviewService.DeleteAsync(id);
        return success ? NoContent() : NotFound();
    }

    // PATCH: api/productreview/5/seller-response
    [HttpPatch("{id}/seller-response")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductReviewDto>> AddSellerResponse(int id, [FromBody] SellerResponseRequest request)
    {
        var result = await _reviewService.AddSellerResponseAsync(id, request.Response);
        return Ok(result);
    }
}

public class SellerResponseRequest
{
    public string Response { get; set; } = string.Empty;
}
