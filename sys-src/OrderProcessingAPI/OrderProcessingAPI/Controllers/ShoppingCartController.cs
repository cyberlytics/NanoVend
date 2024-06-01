using Microsoft.AspNetCore.Mvc;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Service;

namespace OrderProcessingAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class ShoppingCartController : ControllerBase
{
    private readonly ILogger<ShoppingCartService> _logger;
    private readonly ShoppingCartService _shoppingCartService;

    public ShoppingCartController(ILogger<ShoppingCartService> logger)
    {
        _logger = logger;
        _shoppingCartService =
            new ShoppingCartService(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ShoppingCart))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCart([FromBody] string userId) 
    {
        try
        {
            var newCart = await _shoppingCartService.CreateCartAsync(userId);
            return CreatedAtAction(nameof(GetCart), new { cartId = newCart.Id }, newCart);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpGet("{cartId}")]
    public async Task<IActionResult> GetCart(string cartId)
    {
        var cart = await _shoppingCartService.GetCartAsync(cartId);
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