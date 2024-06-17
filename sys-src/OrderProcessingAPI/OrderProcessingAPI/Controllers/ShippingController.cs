using Microsoft.AspNetCore.Mvc;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Service;

namespace OrderProcessingAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class ShippingController : ControllerBase
{
    private readonly IShippingService _shippingService;
    
    public ShippingController(IShippingService shippingService)
    {
        _shippingService = shippingService;
    }
    
    /// <summary>
    /// Gets all available shipping options
    /// </summary>
    /// <returns></returns>
    [HttpGet("options")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetShippingOptions()
    {
        var options = _shippingService.GetShippingOptions();
        return Ok(options);
    }
    
    /// <summary>
    /// Creates a new shipping option
    /// </summary>
    /// <param name="newOption">The new shipping option to be created</param>
    /// <returns></returns>
    [HttpPost("options")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ShippingOption))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddShippingOption([FromBody] ShippingOption newOption)
    {
        try
        {
            await _shippingService.AddShippingOption(newOption);
            return CreatedAtAction(nameof(GetShippingOptions), new { id = newOption.Id }, newOption);
        }
        catch (Exception ex)
        {
            return BadRequest($"An error occurred while adding the shipping option: {ex.Message}");
        }
    }
    
    /// <summary>
    /// Sets a shipping option for a specific order
    /// </summary>
    /// <param name="orderId">The id of the order where the shipping option should be set</param>
    /// <param name="shippingOptionId">The id of the shipping option</param>
    /// <returns></returns>
    [HttpPost("select/{orderId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult SelectShippingOption(int orderId, [FromBody] string shippingOptionId)
    {
        _shippingService.ApplyShippingOption(orderId, shippingOptionId);
        return Ok();
    }

}