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
    /// <summary>
    /// Create a User
    /// </summary>
    /// <param name="dto">Create User DTO</param>
    /// <param name="cancellationToken"></param>
    [HttpPost]
    public GetUserDTO CreateUser([FromQuery] CreateUserDTO dto,
        CancellationToken cancellationToken = default)
    {
        var command = new CreateUserCommand(dto);
        var handler = new CreateUserCommandHandler();
        var ret = handler.handle(command);
        return ret;
    }
}