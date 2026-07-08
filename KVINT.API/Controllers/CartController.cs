using System.Security.Claims;
using KVINT.Core.DTOs.CartItem;
using KVINT.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KVINT.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    // GET: api/cart
    [HttpGet]
    public async Task<ActionResult<CartDto>> GetMyCart()
    {
        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var cart = await _cartService.GetCartAsync(customerId);
        return Ok(cart);
    }

    // POST: api/cart/items
    [HttpPost("items")]
    public async Task<ActionResult<CartDto>> AddItem([FromBody] AddToCartDto dto)
    {
        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var cart = await _cartService.AddItemAsync(customerId, dto);
        return Ok(cart);
    }

    // PUT: api/cart/items/5/quantity
    [HttpPut("items/{cartItemId}/quantity")]
    public async Task<ActionResult<CartDto>> UpdateQuantity(int cartItemId, [FromBody] int quantity)
    {
        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var cart = await _cartService.UpdateItemQuantityAsync(customerId, cartItemId, quantity);
        return Ok(cart);
    }

    // DELETE: api/cart/items/5
    [HttpDelete("items/{cartItemId}")]
    public async Task<ActionResult<CartDto>> RemoveItem(int cartItemId)
    {
        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var success = await _cartService.RemoveItemAsync(customerId, cartItemId);

        if (!success)
            return NotFound();

        var cart = await _cartService.GetCartAsync(customerId);
        return Ok(cart);
    }

    // DELETE: api/cart/clear
    [HttpDelete("clear")]
    public async Task<IActionResult> ClearCart()
    {
        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _cartService.ClearCartAsync(customerId);
        return NoContent();
    }
}