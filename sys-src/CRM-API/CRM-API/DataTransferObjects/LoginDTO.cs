using System.ComponentModel.DataAnnotations;

namespace CRM_API.DataTransferObjects;

/// <summary>
/// Login Data Transfer Object
/// </summary>
public class LoginDto
{
    
}

/// <summary>
/// Get Login Data Transfer Object
/// </summary>
public class GetLoginDto : LoginDto
{
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="eMailAddress"></param>
    /// <param name="password"></param>
    public GetLoginDto(string eMailAddress, string password)
    {
        EMailAddress = eMailAddress;
        Password = password;
    }

    /// <summary>
    /// E-Mail Address
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string EMailAddress { get; set; }

    /// <summary>
    /// Password
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string Password { get; set; }
}