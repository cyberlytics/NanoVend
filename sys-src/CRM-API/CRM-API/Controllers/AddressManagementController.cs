using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using NV_CRM_Service.Aggregates;
using NV_CRM_Service.CommandHandlers;
using NV_CRM_Service.Commands;
using NV_CRM_Service.DataTransferObjects;

namespace NV_CRM_Service.Controllers;

[ApiController]
[Route("[controller]")]
public class AddressManagementController:ControllerBase
{
    private readonly HttpClient _httpClient;
    private readonly ICreateAddressCommandHandler _createAddressCommandHandler;
    
    public AddressManagementController(HttpClient httpClient, ICreateAddressCommandHandler createAddressCommandHandler)
    {
        _httpClient = httpClient;
        _createAddressCommandHandler = createAddressCommandHandler;
    }
    
    [HttpPost("Addresses/{sessionId}")]
    public async Task<IActionResult> CreateAddress(
        [Required][FromRoute] Guid sessionId,
        [FromBody] CreateAddressDTO dto,
        CancellationToken cancellationToken = default)
    {
        var requestUri = "http://nanovend-crm.eu-central-1.elasticbeanstalk.com/UserManagement/SessionDetails/" + sessionId;
        var response = await _httpClient.GetAsync(requestUri);
        var loginSession = new LoginSession();

        if (response.IsSuccessStatusCode)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            loginSession = JsonSerializer.Deserialize<LoginSession>(
                json: await response.Content.ReadAsStringAsync(),
                options: options);
        }
        else
        {
            return StatusCode((int)response.StatusCode, response.ReasonPhrase);
        }
        
        var command = new CreateAddressCommand(dto, loginSession);
        
        try
        {
            var ret = await _createAddressCommandHandler.handle(command, loginSession.UserId);
            return Created(new Uri("about:blank"), ret);
        }
        catch (ArgumentException e)
        {
            return BadRequest(e.Message);
        }
        
    }
}