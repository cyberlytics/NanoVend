using System.ComponentModel.DataAnnotations;

namespace CRM_API.DataTransferObjects;

/// <summary>
/// User Data Transfer Object
/// </summary>
public class UserDto
{
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="firstName"></param>
    /// <param name="lastName"></param>
    public UserDto(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    /// <summary>
    /// First Name
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string FirstName { get; set; }
    
    /// <summary>
    /// Last Name
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string LastName { get; set; }
}

/// <summary>
/// Get User Data Transfer Object
/// </summary>
public class GetUserDto : UserDto
{
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="firstName"></param>
    /// <param name="lastName"></param>
    public GetUserDto(string firstName, string lastName) : base(firstName, lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }
}

/// <summary>
/// Create User Data Transfer Object
/// </summary>
public class CreateUserDto : UserDto
{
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

    /// <summary>
    /// Phone Number
    /// </summary>
    public string PhoneNumber { get; set; }

    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="firstName"></param>
    /// <param name="lastName"></param>
    /// <param name="eMailAddress"></param>
    /// <param name="password"></param>
    /// <param name="phoneNumber"></param>
    public CreateUserDto(string firstName, string lastName, string eMailAddress, string password, string phoneNumber) : base(firstName, lastName)
    {
        EMailAddress = eMailAddress;
        Password = password;
        PhoneNumber = phoneNumber;
        FirstName = firstName;
        LastName = lastName;
    }
}