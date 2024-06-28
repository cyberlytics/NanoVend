using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using OrderProcessingAPI.Api.Catalogue;
using OrderProcessingAPI.Api.CRM;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Service;

namespace OrderProcessingAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class ShoppingCartController : ControllerBase
{
    private readonly ILogger<ShoppingCartController> _logger;
    private readonly IShoppingCartService _shoppingCartService;
    private readonly ICrmApiClient _crmApiClient;
    private readonly ICatalogueApiClient _catalogueApiClient;

    public ShoppingCartController(ILogger<ShoppingCartController> logger, IShoppingCartService shoppingCartService, ICrmApiClient crmApiClient, ICatalogueApiClient catalogueApiClient)
    {
        _logger = logger;
        _shoppingCartService = shoppingCartService;
        _crmApiClient = crmApiClient;
        _catalogueApiClient = catalogueApiClient;
    }

    /// <summary>
    /// Creates a new shopping cart for the given user
    /// </summary>
    /// <param name="sessionId">Id of the current session</param>
    /// <returns></returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ShoppingCart))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCart([FromBody] Guid sessionId) 
    {
        try
        {
            var userId = await _crmApiClient.GetUserId(sessionId.ToString());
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
    [ProducesResponseType(StatusCodes.Status200OK)]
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
    [HttpGet("user/{sessionId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCartByUserId([Required][FromRoute] Guid sessionId)
    {
        var cart = await GetCart(sessionId);
        return Ok(cart);
    }

    /// <summary>
    /// Gets the shopping cart for the given user (re-usable helper method)
    /// </summary>
    /// <param name="sessionId">Session-Id of the user to which the cart belongs to</param>
    /// <returns></returns>
    private async Task<ShoppingCart> GetCart(Guid sessionId)
    {
        var userId = await _crmApiClient.GetUserId(sessionId.ToString());
        var cart = await _shoppingCartService.GetCartByUserIdAsync(userId);
        return cart;
    }

    /// <summary>
    /// Adds an item to the shopping cart
    /// </summary>
    /// <param name="sessionId">Id of the session of the user to determine to which cart the item will be added</param>
    /// <param name="productId">Id of the product to be added to the cart</param>
    /// <param name="quantity">Quantity of the product to be added</param>
    /// <returns></returns>
    [HttpPost("{sessionId:guid}/items")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddItemToCart([Required][FromRoute] Guid sessionId, 
        [Required] string productId, [Required] int quantity)
    {
        try
        {   
            var cart = await GetCart(sessionId);
            if (cart.Id == null) return BadRequest("Cart not found.");
            await _shoppingCartService.AddItemToCart(cart.Id, productId, quantity);
            return Ok();

        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    /// <summary>
    /// Removes an item from the shopping cart
    /// </summary>
    /// <param name="sessionId">Id of the session of the user to determine to which cart the item will be removed</param>
    /// <param name="itemId">Id of the item to be removed</param>
    /// <returns></returns>
    [HttpDelete("{sessionId:guid}/items/{itemId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RemoveItemFromCart([Required][FromRoute] Guid sessionId, string itemId)
    {
        try
        {
            var cart = await GetCart(sessionId);
            if (cart.Id == null) return BadRequest("Cart not found.");
            await _shoppingCartService.RemoveItemFromCart(cart.Id, itemId);
            return Ok($"Item {itemId} removed from cart {cart.Id}");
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
    /// <param name="sessionId">Id of the session to find the corresponding cart</param>
    /// <param name="itemId">Id of the item</param>
    /// <param name="newQuantity">New quantity of the item</param>
    /// <returns></returns>
    [HttpPatch("{sessionId:guid}/items/{itemId}/quantity")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateItemQuantity([Required][FromRoute] Guid sessionId, string itemId, [FromBody] int newQuantity)
    {
        try
        {
            var cart = await GetCart(sessionId);
            if (cart.Id == null) return BadRequest("Cart not found.");
            await _shoppingCartService.UpdateItemQuantity(cart.Id, itemId, newQuantity);
            return Ok($"Updated quantity of item {itemId} in cart {cart.Id} to {newQuantity}");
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
    /// <param name="sessionId">Id of the session to get the corresponding shopping cart</param>
    /// <returns></returns>
    [HttpDelete("{sessionId:guid}/items")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ClearCart([Required][FromRoute] Guid sessionId)
    {
        try
        {
            var cart = await GetCart(sessionId);
            if (cart.Id == null) return BadRequest("Cart not found.");
            await _shoppingCartService.ClearCart(cart.Id);
            return Ok($"The cart {cart.Id} has been cleared.");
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
    
    /// <summary>
    /// Calculates the total price of all combined items in the shopping cart of a user
    /// </summary>
    /// <param name="sessionId">SessionId of the user whose shopping cart will be used for calculation</param>
    /// <returns></returns>
    [HttpGet("{sessionId:guid}/cart/total")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetShoppingCartTotalPrice([Required][FromRoute]Guid sessionId)
    {
        try
        {
            var cart = await GetCart(sessionId);
            var productIds = cart.Items.Select(item => item.ProductId).Distinct();
            var productPrices = await _catalogueApiClient.GetProductPrices(productIds);
            if (cart.Id == null)
            {
                return NotFound($"Cart {cart.Id} not found.");
            }
            var totalPrice = await _shoppingCartService.GetShoppingCartTotalPrice(cart.Id ,productPrices);
            return Ok(totalPrice);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    /// <summary>
    /// Returns detailed Information of all the products in the shopping cart of the user that belongs to the given sessionId
    /// </summary>
    /// <param name="sessionId">SessionId of the user</param>
    /// <returns></returns>
    [HttpGet("{sessionId:guid}/cart/products")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetDetailedProductsInCart([Required][FromRoute]Guid sessionId)
    {
        try
        {
            var shoppingCart = await GetCart(sessionId);
            var productIds = shoppingCart.Items.Select(item => item.ProductId).Distinct();
            var products = await _catalogueApiClient.GetProductDetailsForIds(productIds);
            return Ok(products);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}