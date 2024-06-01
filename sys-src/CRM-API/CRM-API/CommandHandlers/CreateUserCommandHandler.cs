using CRM_API.EntityFramework;
using NV_CRM_Service.Commands;
using NV_CRM_Service.DataTransferObjects;
using NV_CRM_Service.Services;

namespace NV_CRM_Service.CommandHandlers;


public class CreateUserCommandHandler
{
    private UserORM _userService;
    public CreateUserCommandHandler() {
        _userService = new UserORM(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
    }

    public GetUserDTO handle(CreateUserCommand command)
    {
        var user = _userService.CreateUserORM(command);
        EMailService.SendEmail(command.Dto.EMailAddress, "Your NanoVend Registration",
            "Dear " + command.Dto.FirstName + " " + command.Dto.LastName + ",\n your E-Mail-Address was registered on NanoVend.\nSincerly,\nYour NanoVend Team");
        return new GetUserDTO()
        {
            FirstName = command.Dto.FirstName,
            LastName = command.Dto.LastName
        };
    }
}