using System.ComponentModel.DataAnnotations;

namespace NV_CRM_Service.DataTransferObjects;

public class LoginDTO
{
    
}

public class GetLoginDTO : LoginDTO
{
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string EMailAddress { get; set; }

    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string Password { get; set; }
}