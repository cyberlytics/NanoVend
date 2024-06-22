using System.ComponentModel.DataAnnotations;

namespace NV_CRM_Service.DataTransferObjects;

public class AddressTemplateDTO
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

public class CreateBillingAddressDTO : AddressTemplateDTO
{
    
}

public class CreateShippingAddressDTO : AddressTemplateDTO
{
    
}
public class CreateAddressDTO
{
    public CreateShippingAddressDTO ShippingAddress { get; set; }
    public bool sameAsShipping { get; set; }
    public CreateBillingAddressDTO? BillingAddress { get; set; }
}

public class GetBillingAddressDTO : AddressTemplateDTO
{
    
}

public class GetShippingAddressDTO : AddressTemplateDTO
{
    
}
public class GetAddressDTO
{
    public GetShippingAddressDTO ShippingAddress { get; set; }
    public GetBillingAddressDTO BillingAddress { get; set; }
}
public class AddressDTO
{
    
}