using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using CRM_API.Aggregates.UserAggregates;
using CRM_API.CommandHandlers;
using CRM_API.Commands;
using CRM_API.DataTransferObjects;
using Microsoft.AspNetCore.Mvc;

namespace CRM_API.Controllers;

/// <summary>
/// Payment Management Controller
/// </summary>
[ApiController]
[Route("[controller]")]
public class PaymentManagementController:ControllerBase
{
    private readonly HttpClient _httpClient;
    private readonly ICreateCreditCardCommandHandler _createCreditCardCommandHandler;
    
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="httpClient"></param>
    /// <param name="createCreditCardCommandHandler"></param>
    public PaymentManagementController(HttpClient httpClient, ICreateCreditCardCommandHandler createCreditCardCommandHandler)
    {
        _httpClient = httpClient;
        _createCreditCardCommandHandler = createCreditCardCommandHandler;
    }
    
    /// <summary>
    /// DO NOT PUT YOUR REAL CREDIT CARD INFORMATION HERE!!!!!!!!
    /// Adds a credit card to the user's account
    /// </summary>
    /// <param name="sessionId">session parameter</param>
    /// <param name="dto">Credit Card Info</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("Credit-Cards/{sessionId}")]
    public async Task<IActionResult> CreateCreditCard(
        [Required][FromRoute] Guid sessionId,
        [FromBody] CreateCreditCardDto dto,
        CancellationToken cancellationToken = default)
    {
        var requestUri = "http://nanovend-crm.eu-central-1.elasticbeanstalk.com/UserManagement/SessionDetails/" + sessionId;
        var response = await _httpClient.GetAsync(requestUri);
        LoginSession? loginSession;

        if (response.IsSuccessStatusCode)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            loginSession = JsonSerializer.Deserialize<LoginSession>(
                json: await response.Content.ReadAsStringAsync(),
                options: options);
            if (loginSession == null)
            {
                return BadRequest("LoginSession is null");
            }
        }
        else
        {
            return StatusCode((int)response.StatusCode, response.ReasonPhrase);
        }
        
        var command = new CreateCreditCardCommand(dto, loginSession);
        
        try
        {
            var ret = await _createCreditCardCommandHandler.Handle(command);
            return Created(new Uri("about:blank"), ret);
        }
        catch (ArgumentException e)
        {
            return BadRequest(e.Message);
        }
        
    }
}