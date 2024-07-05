using CRM_API.Aggregates.UserAggregates;
using CRM_API.Commands;
using CRM_API.DataTransferObjects;
using CRM_API.EntityFramework;
using CRM_API.Services;

namespace CRM_API.CommandHandlers;

/// <summary>
/// Create User Command Handler
/// </summary>
public interface ICreateUserCommandHandler
{
    /// <summary>
    /// Handler methode
    /// </summary>
    /// <param name="command"></param>
    /// <param name="sessionId"></param>
    /// <returns></returns>
    Task<GetUserDto> Handle(CreateUserCommand command, Guid sessionId);
}

/// <summary>
/// Create User Command Handler
/// </summary>
public class CreateUserCommandHandler : ICreateUserCommandHandler
{
    private readonly UserOrm _userService;
    private readonly EMailService _eMailService;

    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="userService"></param>
    public CreateUserCommandHandler(UserOrm userService)
    {
        _userService = userService;
        _eMailService = new EMailService();
    }

    /// <summary>
    /// Handler methode
    /// </summary>
    /// <param name="command"></param>
    /// <param name="sessionId"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public async Task<GetUserDto> Handle(CreateUserCommand command, Guid sessionId)
    {
        var users = await _userService.GetByEmail(command.Dto.EMailAddress);
        if (users.Count != 0)
        {
            throw new ArgumentException("The Email " + command.Dto.EMailAddress + " is already existent in the system");
        }
        var user = await _userService.CreateUserOrm(command);
        var session = new LoginSession(user.Id, user.UserRole, sessionId);
        await _userService.CreateSession(session);
        _eMailService.SendEmail(user.EMailAddress, "Your NanoVend Registration",
            "Dear " + user.FirstName + " " + user.LastName + ",\n your E-Mail-Address was registered on NanoVend.\nSincerly,\nYour NanoVend Team");
        return new GetUserDto(user.FirstName, user.LastName);
    }
}
