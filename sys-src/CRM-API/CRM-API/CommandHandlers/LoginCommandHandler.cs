using CRM_API.EntityFramework;
using NV_CRM_Service.Aggregates;
using NV_CRM_Service.Commands;
using NV_CRM_Service.Services;

namespace NV_CRM_Service.CommandHandlers;

public interface ILoginCommandHandler
{
    Task<LoginSession> handle(LoginCommand command, Guid sessionId);
}

public class LoginCommandHandler: ILoginCommandHandler
{
    private readonly UserORM _userORM;
    private readonly LoginService _loginService;
    public LoginCommandHandler()
    {
        _userORM = new UserORM(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
        _loginService = new LoginService();
    }

    public async Task<LoginSession> handle(LoginCommand command, Guid sessionId)
    {
        var users = _userORM.GetByEmail(command.EMailAddress);
        try
        {
            var session = _loginService.login(users, command.Password, sessionId);
            _userORM.CreateSession(session);
            return session;
        }
        catch(Exception e)
        {
            throw e;
        }
    }
}