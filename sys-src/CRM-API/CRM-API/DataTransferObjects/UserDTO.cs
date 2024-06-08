using System.ComponentModel.DataAnnotations;
using NV_CRM_Service.Aggregates;

namespace NV_CRM_Service.DataTransferObjects;

public class UserDTO
{
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string FirstName { get; set; }
    
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string LastName { get; set; }
}

public class GetUserDTO : UserDTO
{
}

public class CreateUserDTO : UserDTO
{
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string EMailAddress { get; set; }
    
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string Password { get; set; }

    public string PhoneNumber { get; set; }
}