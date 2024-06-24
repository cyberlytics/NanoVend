using NV_CRM_Service.DataTransferObjects;

namespace NV_CRM_Service.Commands;


public class LoginCommand
{
    public string EMailAddress { get; set; }
    
    public string Password { get; set; }

    public LoginCommand()
    {
        
    }
    public LoginCommand(GetLoginDTO dto)
    {
        EMailAddress = dto.EMailAddress;
        Password = dto.Password;
    }
}