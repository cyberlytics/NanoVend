using NV_CRM_Service.DataTransferObjects;

namespace NV_CRM_Service.Commands;


/// <summary>
/// Login Command
/// </summary>
public class LoginCommand
{
    public string EMailAddress { get; set; }
    
    public string Password { get; set; }
    
    /// <summary>
    /// Constructor for the LoginCommand
    /// </summary>
    /// <param name="dto"></param>
    public LoginCommand(GetLoginDto dto)
    {
        EMailAddress = dto.EMailAddress;
        Password = dto.Password;
    }
    
    /// <summary>
    /// Default constructor
    /// </summary>
    public LoginCommand()
    {
    }
}