using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using CRM_API.Aggregates.UserAggregates;
using CRM_API.CommandHandlers;
using CRM_API.Commands;
using CRM_API.DataTransferObjects;
using CRM_API.Queries;
using CRM_API.QueryHandlers;
using Microsoft.AspNetCore.Mvc;

namespace CRM_API.Controllers;

/// <summary>
/// Address Management Controller
/// </summary>
[ApiController]
[Route("[controller]")]
public class AddressManagementController:ControllerBase
{
    private readonly HttpClient _httpClient;
    private readonly ICreateAddressCommandHandler _createAddressCommandHandler;
    private readonly IGetAddressQueryHandler _getAddressQueryHandler;

    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="httpClient"></param>
    /// <param name="createAddressCommandHandler"></param>
    /// <param name="getAddressQueryHandler"></param>
    public AddressManagementController(HttpClient httpClient, ICreateAddressCommandHandler createAddressCommandHandler, IGetAddressQueryHandler getAddressQueryHandler)
    {
        _httpClient = httpClient;
        _createAddressCommandHandler = createAddressCommandHandler;
        _getAddressQueryHandler = getAddressQueryHandler;
    }
    
    /// <summary>
    /// Create Address
    /// </summary>
    /// <param name="sessionId"></param>
    /// <param name="dto"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("Addresses/{sessionId}")]
    public async Task<IActionResult> CreateAddress(
        [Required][FromRoute] Guid sessionId,
        [FromBody] CreateAddressDto dto,
        CancellationToken cancellationToken = default)
    {
        var requestUri = "http://nanovend-crm.eu-central-1.elasticbeanstalk.com/UserManagement/SessionDetails/" + sessionId;
        var response = await _httpClient.GetAsync(requestUri);
        LoginSession loginSession;

        if (response.IsSuccessStatusCode)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            loginSession = JsonSerializer.Deserialize<LoginSession>(
                json: await response.Content.ReadAsStringAsync(),
                options: options)!;
        }
        else
        {
            return StatusCode((int)response.StatusCode, response.ReasonPhrase);
        }
        
        var command = new CreateAddressCommand(dto, loginSession);
        
        try
        {
            var ret = await _createAddressCommandHandler.Handle(command);
            return Created(new Uri("about:blank"), ret);
        }
        catch (ArgumentException e)
        {
            return BadRequest(e.Message);
        }
        
    }

    /// <summary>
    /// Get Address
    /// </summary>
    /// <param name="sessionId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpGet("Addresses/{sessionId}")]
    public async Task<IActionResult> GetAddress(
        [Required][FromRoute] Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        var requestUri = "http://nanovend-crm.eu-central-1.elasticbeanstalk.com/UserManagement/SessionDetails/" + sessionId;
        var response = await _httpClient.GetAsync(requestUri);
        LoginSession loginSession;

        if (response.IsSuccessStatusCode)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            loginSession = JsonSerializer.Deserialize<LoginSession>(
                json: await response.Content.ReadAsStringAsync(),
                options: options)!;
        }
        else
        {
            return StatusCode((int)response.StatusCode, response.ReasonPhrase);
        }

        var query = new GetAddressQuery(loginSession);
        var ret = await _getAddressQueryHandler.handle(query);
        if(ret == null || ret.Count == 0)
        {
            return NotFound();
        }
        else
        {
            return Ok(ret);
        }
    }
}