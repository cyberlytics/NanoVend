using Microsoft.AspNetCore.Mvc;
using OrderProcessingAPI.Api.CRM;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Service;

namespace OrderProcessingAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class ShippingController : ControllerBase
{
    private readonly ILogger<ShippingController> _logger;
    private readonly IShippingService _shippingService;
    private readonly ICrmApiClient _crmApiClient;
    
    public ShippingController(IShippingService shippingService, ILogger<ShippingController> logger, ICrmApiClient crmApiClient)
    {
        _shippingService = shippingService;
        _logger = logger;
        _crmApiClient = crmApiClient;
    }
    
    /// <summary>
    /// Gets all available shipping options
    /// </summary>
    /// <returns></returns>
    [HttpGet("options")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetShippingOptions()
    {
        var options =  await _shippingService.GetShippingOptions();
        return Ok(options);
    }

    /// <summary>
    /// Creates a new shipping option
    /// </summary>
    /// <param name="newOption">The new shipping option to be created</param>
    /// <param name="sessionId">Session-Id of the user trying to add the new shipping option</param>
    /// <returns></returns>
    [HttpPost("options")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ShippingOption))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddShippingOption([FromBody] ShippingOption newOption, Guid sessionId)
    {
        try
        {
            var role = await _crmApiClient.GetRole(sessionId.ToString());
            if (role != (int) Role.Administrator)
            {
                _logger.LogError($"User with session ID {sessionId} does not have the required permissions to add a shipping option.");
                return BadRequest($"User with session ID {sessionId} does not have the required permissions to add a shipping option.");
            }
            await _shippingService.AddShippingOption(newOption);
            return CreatedAtAction(nameof(GetShippingOptions), new { id = newOption.Id }, newOption);
        }
        catch (Exception ex)
        {
            _logger.LogError($"An error occurred while adding the shipping option: {ex.Message}");
            return StatusCode(500, "An unexpected error occurred while adding a shipping option");
        }
    }

    /// <summary>
    /// Deletes a shipping option
    /// </summary>
    /// <param name="optionId">The id of the option to be deleted</param>
    /// <param name="sessionId">Session-Id of the user trying to delete the shipping option</param>
    /// <returns></returns>
    [HttpDelete("options/{optionId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteShippingOption(string optionId, Guid sessionId)
    {
        try
        {
            var role = await _crmApiClient.GetRole(sessionId.ToString());
            if (role != (int) Role.Administrator)
            {
                _logger.LogError($"User with session ID {sessionId} does not have the required permissions to delete a shipping option.");
                return BadRequest($"User with session ID {sessionId} does not have the required permissions to delete a shipping option.");
            }
            await _shippingService.DeleteShippingOption(optionId);
            return Ok($"Shipping option with ID {optionId} has been successfully deleted.");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting shipping option: {ex.Message}");
            return StatusCode(500, "An unexpected error occurred while deleting a shipping option");
        }
    }
}