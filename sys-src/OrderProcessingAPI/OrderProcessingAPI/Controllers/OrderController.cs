using Microsoft.AspNetCore.Mvc;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Service;

namespace OrderProcessingAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;
    
    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] Order order)
    {
        try
        {
            var orderId = await _orderService.CreateOrder(order);
            return CreatedAtAction(nameof(GetOrderById), new { id = orderId }, order);
        }
        catch (Exception ex)
        {
            return BadRequest($"An error occurred while creating the order: {ex.Message}");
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
    [HttpPost("applyShippingOption/{orderId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> SelectShippingOption(int orderId, [FromBody] string shippingOptionId)
    {
        await _orderService.ApplyShippingOption(orderId, shippingOptionId);
        return Ok();
    }
}