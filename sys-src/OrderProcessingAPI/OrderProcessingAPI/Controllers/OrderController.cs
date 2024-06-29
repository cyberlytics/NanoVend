using Microsoft.AspNetCore.Mvc;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Service;

namespace OrderProcessingAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrderController> _logger;
    
    public OrderController(IOrderService orderService, ILogger<OrderController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }
    
    [HttpPost("create/{cartId}/{shippingOptionId}")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOrder(string cartId, string shippingOptionId)
    {
        try
        {
            var order = await _orderService.CreateOrderFromCartAsync(cartId, shippingOptionId);
            return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating order");
            return BadRequest(ex.Message);
        }
    }
    
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById(string id)
    {
        try
        {
            var order = await _orderService.GetOrderById(id);
            return Ok(order);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest($"An error occurred: {ex.Message}");
        }
    }
    
    /// <summary>
    /// Sets a shipping option for a specific order
    /// </summary>
    /// <param name="orderId">The id of the order where the shipping option should be set</param>
    /// <param name="shippingOptionId">The id of the shipping option</param>
    /// <returns></returns>
    [HttpPut("apply-shipping-option/{orderId}/{shippingOptionId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ApplyShippingOption(string orderId, string shippingOptionId)
    {
        try
        {
            await _orderService.ApplyShippingOption(orderId, shippingOptionId);
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error applying shipping option");
            return BadRequest(ex.Message);
        }
    }
}