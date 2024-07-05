using CRM_API.DataTransferObjects;

namespace CRM_API.Commands;


/// <summary>
/// Login Command
/// </summary>
public class LoginCommand
{
    /// <summary>
    /// E-Mail Address of the User
    /// </summary>
    public string EMailAddress { get; set; }
    
    /// <summary>
    /// 
    /// </summary>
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
}