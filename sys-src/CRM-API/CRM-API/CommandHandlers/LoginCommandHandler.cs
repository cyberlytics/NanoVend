using CRM_API.Aggregates.UserAggregates;
using CRM_API.Commands;
using CRM_API.EntityFramework;
using CRM_API.Services;

namespace CRM_API.CommandHandlers;

/// <summary>
/// Login Command Handler
/// </summary>
public interface ILoginCommandHandler
{
    /// <summary>
    /// Handler methode
    /// </summary>
    /// <param name="command"></param>
    /// <param name="sessionId"></param>
    /// <returns></returns>
    Task<LoginSession> Handle(LoginCommand command, Guid sessionId);
}

/// <summary>
/// Login Command Handler
/// </summary>
public class LoginCommandHandler: ILoginCommandHandler
{
    private readonly UserOrm _userOrm;
    private readonly LoginService _loginService;
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="userService"></param>
    /// <param name="loginService"></param>
    public LoginCommandHandler(UserOrm userService, LoginService loginService)
    {
        _userOrm = userService;
        _loginService = loginService;
    }

    /// <summary>
    /// Handler methode
    /// </summary>
    /// <param name="command"></param>
    /// <param name="sessionId"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public async Task<LoginSession> Handle(LoginCommand command, Guid sessionId)
    {
        var users = await _userOrm.GetByEmail(command.EMailAddress);
        try
        {
            var session = _loginService.Login(users, command.Password, sessionId);
            await _userOrm.CreateSession(session);
            return session;
        }
        catch(Exception e)
        {
            throw e;
        }
    }
}