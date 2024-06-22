using System.ComponentModel.DataAnnotations;

namespace NV_CRM_Service.DataTransferObjects;

public class AddressTemplateDto
{
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string Street { get; set; }

    [Required(AllowEmptyStrings = false)]
    [StringLength(10)]
    public string HouseNumber { get; set; }

    [Required]
    [Range(10000, 99999)]
    public int ZipCode { get; set; }
    
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string City { get; set; }
    
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string Country { get; set; }
}

public class CreateBillingAddressDto : AddressTemplateDto
{
    
}

public class CreateShippingAddressDto : AddressTemplateDto
{
    
}
public class CreateAddressDto
{
    public CreateShippingAddressDto ShippingAddress { get; set; }
    public bool SameAsShipping { get; set; }
    public CreateBillingAddressDto? BillingAddress { get; set; }
}

public class GetBillingAddressDto : AddressTemplateDto
{
    
}

public class GetShippingAddressDto : AddressTemplateDto
{
    
}
public class GetAddressDto
{
    public GetShippingAddressDto ShippingAddress { get; set; }
    public GetBillingAddressDto BillingAddress { get; set; }
}
public class AddressDto
{
    
}