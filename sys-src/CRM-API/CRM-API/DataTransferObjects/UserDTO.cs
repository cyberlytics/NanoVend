using System.ComponentModel.DataAnnotations;
using NV_CRM_Service.Aggregates;

namespace NV_CRM_Service.DataTransferObjects;

public class UserDTO
{
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string FirstName;
    
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string LastName;
}

public class GetUserDTO : UserDTO
{
}

public class CreateUserDTO : UserDTO
{
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string EMailAddress;
    
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string Password;

    public string PhoneNumber;
}