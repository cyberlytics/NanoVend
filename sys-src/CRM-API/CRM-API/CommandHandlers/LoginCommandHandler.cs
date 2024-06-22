using CRM_API.EntityFramework;
using NV_CRM_Service.Aggregates;
using NV_CRM_Service.Commands;
using NV_CRM_Service.Services;

namespace NV_CRM_Service.CommandHandlers;

public interface ILoginCommandHandler
{
    Task<LoginSession> Handle(LoginCommand command, Guid sessionId);
}

public class LoginCommandHandler: ILoginCommandHandler
{
    private readonly UserOrm _userOrm;
    private readonly LoginService _loginService;
    public LoginCommandHandler(UserOrm userService, LoginService loginService)
    {
        _userOrm = userService;
        _loginService = loginService;
    }

    public async Task<LoginSession> Handle(LoginCommand command, Guid sessionId)
    {
        var users = _userOrm.GetByEmail(command.EMailAddress);
        try
        {
            var session = _loginService.Login(users, command.Password, sessionId);
            _userOrm.CreateSession(session);
            return session;
        }
        catch(Exception e)
        {
            throw e;
        }
    }
}