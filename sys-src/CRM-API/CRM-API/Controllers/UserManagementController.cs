using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using CRM_API.Queries;
using CRM_API.QueryHandlers;
using Microsoft.AspNetCore.Mvc;
using NV_CRM_Service.CommandHandlers;
using NV_CRM_Service.Commands;
using NV_CRM_Service.DataTransferObjects;
using NV_CRM_Service.Services;

namespace NV_CRM_Service.Controllers;

[ApiController]
[Route("[controller]")]
public class UserManagementController: ControllerBase
{
    private readonly ICreateUserCommandHandler _createUserCommandHandler;
    private readonly ILoginCommandHandler _loginCommandHandler;
    private readonly IGetSessionDetailsQueryHandler _getSessionDetailsQueryHandler;
    
    public UserManagementController(ICreateUserCommandHandler createUserCommandHandler, ILoginCommandHandler loginCommandHandler, IGetSessionDetailsQueryHandler getSessionDetailsQueryHandler)
    {
        _createUserCommandHandler = createUserCommandHandler;
        _loginCommandHandler = loginCommandHandler;
        _getSessionDetailsQueryHandler = getSessionDetailsQueryHandler;
    }
    
    /// <summary>
    /// Generate a Session ID
    /// </summary>
    /// <param name="cancellationToken"></param>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GetUserDTO))]
    public async Task<IActionResult> GetSessionId(CancellationToken cancellationToken = default)
    {
        var handler = new GetSessionIdQueyHandler();
        var ret = await handler.handle();
        return Ok(ret);
    }
    
    /// <summary>
    /// Get Session Details
    /// </summary>
    /// <param name="cancellationToken"></param>
    [HttpGet("SessionDetails/{sessionId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GetUserDTO))]
    public async Task<IActionResult> GetSessionDetails(
        [Required][FromRoute] Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        var query = new GetSessionDetailsQuery(sessionId);
        var ret = await _getSessionDetailsQueryHandler.Handle(query);
        return Ok(ret);
    }
    
    /// <summary>
    /// Create a User
    /// </summary>
    /// <param name="dto">Create User DTO</param>
    /// <param name="cancellationToken"></param>
    [HttpPost("Users/{sessionId}")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(GetUserDTO))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> CreateUser(
        [Required][FromRoute] Guid sessionId,
        [FromBody] CreateUserDTO dto,
        CancellationToken cancellationToken = default)
    {
        var command = new CreateUserCommand(dto);
        try
        {
            var ret = await _createUserCommandHandler.handle(command, sessionId);
            return Created(new Uri("about:blank"), ret);
        }
        catch (ArgumentException e)
        {
            return BadRequest(e.Message);
        }
    }
    
    /// <summary>
    /// Login a User Account
    /// </summary>
    /// <param name="dto">LoginDTO</param>
    /// <param name="cancellationToken"></param>
    [HttpPost("Login/{sessionId}")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(GetUserDTO))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> LoginUser(
        [Required][FromRoute] Guid sessionId,
        [FromBody] GetLoginDTO dto,
        CancellationToken cancellationToken = default)
    {
        var command = new LoginCommand(dto);
        try
        {
            var ret = await _loginCommandHandler.handle(command, sessionId);
            return Created(new Uri("about:blank"), ret);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}