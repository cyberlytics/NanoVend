using CRM_API.EntityFramework;
using NV_CRM_Service.Commands;
using NV_CRM_Service.DataTransferObjects;
using NV_CRM_Service.Services;

namespace NV_CRM_Service.CommandHandlers;

public interface ICreateUserCommandHandler
{
    Task<GetUserDto> Handle(CreateUserCommand command, Guid sessionId);
}

public class CreateUserCommandHandler : ICreateUserCommandHandler
{
    private readonly UserOrm _userService;
    private readonly EMailService _eMailService;

    public CreateUserCommandHandler(UserOrm userService)
    {
        _userService = userService;
        _eMailService = new EMailService();
    }

    public async Task<GetUserDto> Handle(CreateUserCommand command, Guid sessionId)
    {
        if (_userService.GetByEmail(command.Dto.EMailAddress).Count != 0)
        {
            throw new ArgumentException("The Email " + command.Dto.EMailAddress + " is already existent in the system");
        }
        var user = _userService.CreateUserOrm(command);
        var session = _userService.CreateSession(user.Id, sessionId, user.UserRole);
        _eMailService.SendEmail(user.EMailAddress, "Your NanoVend Registration",
            "Dear " + user.FirstName + " " + user.LastName + ",\n your E-Mail-Address was registered on NanoVend.\nSincerly,\nYour NanoVend Team");
        return new GetUserDto()
        {
            FirstName = user.FirstName,
            LastName = user.LastName
        };
    }
}
