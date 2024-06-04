using Microsoft.AspNetCore.Mvc;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Service;

namespace OrderProcessingAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class ShoppingCartController : ControllerBase
{
    private readonly ILogger<ShoppingCartService> _logger;
    private readonly IShoppingCartService _shoppingCartService;

    public ShoppingCartController(ILogger<ShoppingCartService> logger, IShoppingCartService shoppingCartService)
    {
        _logger = logger;
        _shoppingCartService = shoppingCartService;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ShoppingCart))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCart([FromBody] string userId) 
    {
        try
        {
            var newCart = await _shoppingCartService.CreateCartAsync(userId);
            return CreatedAtAction(nameof(GetCartByCartId), new { cartId = newCart.Id }, newCart);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpGet("{cartId}")]
    public async Task<IActionResult> GetCartByCartId(string cartId)
    {
        var cart = await _shoppingCartService.GetCartByCartIdAsync(cartId);
        if (cart == null)
        {
            return NotFound();
        }
        return Ok(cart);
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetCartByUserId(string userId)
    {
        var cart = await _shoppingCartService.GetCartByUserIdAsync(userId);
        if (cart == null)
        {
            return NotFound();
        }

        return Ok(cart);
    }
    
    [HttpPost("{cartId}/items")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddItemToCart(string cartId, [FromBody] CartItem item)
    {
        try
        {
            await _shoppingCartService.AddItemToCart(cartId, item);
            return Ok();
        }
        catch (System.Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}