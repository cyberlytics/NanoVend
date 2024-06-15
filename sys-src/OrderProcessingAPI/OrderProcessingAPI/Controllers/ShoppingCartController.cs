using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using OrderProcessingAPI.Api;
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

    /// <summary>
    /// Creates a new shopping cart for the given user
    /// </summary>
    /// <param name="userId">Id of the user</param>
    /// <returns></returns>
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
    
    /// <summary>
    ///  Gets the shopping cart with for given cartId
    /// </summary>
    /// <param name="cartId">Id of the cart</param>
    /// <returns></returns>
    [HttpGet("cart/{cartId}")]
    public async Task<IActionResult> GetCartByCartId(string cartId)
    {
        var cart = await _shoppingCartService.GetCartByCartIdAsync(cartId);
        return Ok(cart);
    }

    /// <summary>
    /// Gets the shopping cart for the given user
    /// </summary>
    /// <param name="sessionId">Session-Id of the user to which the cart belongs to</param>
    /// <returns></returns>
    [HttpGet("user/{sessionId}")]
    public async Task<IActionResult> GetCartByUserId([Required][FromRoute] Guid sessionId)
    {
        CrmApiClient apiClient = new CrmApiClient();
        string userId = await apiClient.getUserId(sessionId.ToString());
        
        var cart = await _shoppingCartService.GetCartByUserIdAsync(userId);
        return Ok(cart);
    }
    
    /// <summary>
    /// Adds an item to the shopping cart
    /// </summary>
    /// <param name="cartId">Id of the cart to which the item will be added</param>
    /// <param name="item">Item to be added</param>
    /// <returns></returns>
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
    
    /// <summary>
    /// Removes an item from the shopping cart
    /// </summary>
    /// <param name="cartId">Id of the cart from which the item will be removed</param>
    /// <param name="itemId">Id of the item to be removed</param>
    /// <returns></returns>
    [HttpDelete("{cartId}/items/{itemId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RemoveItemFromCart(string cartId, string itemId)
    {
        try
        {
            await _shoppingCartService.RemoveItemFromCart(cartId, itemId);
            return Ok($"Item {itemId} removed from cart {cartId}");
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError($"Error removing item from cart: {ex.Message}");
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Unexpected error: {ex.Message}");
            return StatusCode(500, "An unexpected error occurred");
        }
    }
    
    /// <summary>
    /// Updates the quantity of an item in the shopping cart
    /// </summary>
    /// <param name="cartId">Id if the cart in which the item is</param>
    /// <param name="itemId">Id of the item</param>
    /// <param name="newQuantity">New quantity of the item</param>
    /// <returns></returns>
    [HttpPatch("{cartId}/items/{itemId}/quantity")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateItemQuantity(string cartId, string itemId, [FromBody] int newQuantity)
    {
        try
        {
            await _shoppingCartService.UpdateItemQuantity(cartId, itemId, newQuantity);
            return Ok($"Updated quantity of item {itemId} in cart {cartId} to {newQuantity}");
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid quantity update attempt.");
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Failed to update item quantity.");
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred.");
            return StatusCode(500, "An unexpected error occurred while updating item quantity.");
        }
    }
    
    /// <summary>
    /// Clears the shopping cart by removing all items from it
    /// </summary>
    /// <param name="cartId">Id of the shopping cart to be cleared</param>
    /// <returns></returns>
    [HttpDelete("{cartId}/items")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ClearCart(string cartId)
    {
        try
        {
            await _shoppingCartService.ClearCart(cartId);
            return Ok($"The cart {cartId} has been cleared.");
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to clear the cart.");
            return StatusCode(500, "An unexpected error occurred while clearing the cart.");
        }
    }
}