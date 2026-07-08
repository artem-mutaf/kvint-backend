using System.Security.Claims;
using KVINT.Core.DTOs.Favorite;
using KVINT.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KVINT.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class FavoriteController : ControllerBase
{
    private readonly IFavoriteService _favoriteService;

    public FavoriteController(IFavoriteService favoriteService)
    {
        _favoriteService = favoriteService;
    }

    private int GetCustomerId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET: api/favorite
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FavoriteDto>>> GetAll()
    {
        var favorites = await _favoriteService.GetByCustomerIdAsync(GetCustomerId());
        return Ok(favorites);
    }

    // GET: api/favorite/5
    [HttpGet("{id}")]
    public async Task<ActionResult<FavoriteDto>> GetWithItems(int id)
    {
        var favorite = await _favoriteService.GetWithItemsAsync(id);
        return favorite != null ? Ok(favorite) : NotFound();
    }

    // POST: api/favorite
    [HttpPost]
    public async Task<ActionResult<FavoriteDto>> Create([FromBody] CreateFavoriteDto dto)
    {
        var created = await _favoriteService.CreateAsync(GetCustomerId(), dto);
        return CreatedAtAction(nameof(GetWithItems), new { id = created.Id }, created);
    }

    // DELETE: api/favorite/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _favoriteService.DeleteAsync(id);
        return success ? NoContent() : NotFound();
    }

    // POST: api/favorite/5/items
    [HttpPost("{id}/items")]
    public async Task<ActionResult<FavoriteDto>> AddItem(int id, [FromBody] AddFavoriteItemDto dto)
    {
        var result = await _favoriteService.AddItemAsync(id, dto);
        return Ok(result);
    }

    // DELETE: api/favorite/5/items/10
    [HttpDelete("{id}/items/{productId}")]
    public async Task<IActionResult> RemoveItem(int id, int productId)
    {
        var success = await _favoriteService.RemoveItemAsync(id, productId);
        return success ? NoContent() : NotFound();
    }

    // POST: api/favorite/toggle/5
    [HttpPost("toggle/{productId}")]
    public async Task<ActionResult<ToggleFavoriteResultDto>> Toggle(int productId)
    {
        var result = await _favoriteService.ToggleAsync(GetCustomerId(), productId);
        return Ok(result);
    }

    // GET: api/favorite/product-ids
    [HttpGet("product-ids")]
    public async Task<ActionResult<int[]>> GetProductIds()
    {
        var ids = await _favoriteService.GetFavoriteProductIdsAsync(GetCustomerId());
        return Ok(ids);
    }
}
