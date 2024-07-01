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
    
    /// <summary>
    /// Creates an order from a cart
    /// </summary>
    /// <param name="cartId">Id of the cart which is used in order creation</param>
    /// <param name="shippingOptionId">Id of the shipping option to be used for the order</param>
    /// <returns></returns>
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
    
    /// <summary>
    /// Gets an order by its id
    /// </summary>
    /// <param name="id">Id of the order</param>
    /// <returns></returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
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
    
    /// <summary>
    /// Updates the status of an order to the new given status
    /// </summary>
    /// <param name="orderId">Id of the order</param>
    /// <param name="newStatus">The new status to be set on the order</param>
    /// <returns></returns>
    [HttpPut("update-status/{orderId}/{newStatus}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateOrderStatus(string orderId, OrderStatus newStatus)
    {
        try
        {
            await _orderService.UpdateOrderStatus(orderId, newStatus);
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating order status");
            return BadRequest(ex.Message);
        }
    }
    
    /// <summary>
    /// Gets detailed information about the order
    /// </summary>
    /// <param name="orderId">Id of the order</param>
    /// <returns></returns>
    [HttpGet("details/{orderId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetOrderDetails(string orderId)
    {
        try
        {
            var orderDetails = await _orderService.GetOrderDetails(orderId);
            return Ok(orderDetails);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting order details");
            return BadRequest(ex.Message);
        }
    }
    
    /// <summary>
    /// Estimates the delivery date of the order
    /// </summary>
    /// <param name="orderId">Id of the order</param>
    /// <returns></returns>
    [HttpGet("estimate-delivery/{orderId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EstimateDeliveryDate(string orderId)
    {
        try
        {
            var estimatedDeliveryDate = await _orderService.EstimateDeliveryDate(orderId);
            return Ok(new { EstimatedDeliveryDate = estimatedDeliveryDate });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error estimating delivery date");
            return BadRequest(ex.Message);
        }
    }
}