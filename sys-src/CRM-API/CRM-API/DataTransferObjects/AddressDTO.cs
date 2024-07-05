using System.ComponentModel.DataAnnotations;

namespace CRM_API.DataTransferObjects;

/// <summary>
/// Address Template Data Transfer Object
/// </summary>
public class AddressTemplateDto
{
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="street"></param>
    /// <param name="houseNumber"></param>
    /// <param name="zipCode"></param>
    /// <param name="city"></param>
    /// <param name="country"></param>
    public AddressTemplateDto(string street, string houseNumber, int zipCode, string city, string country)
    {
        Street = street;
        HouseNumber = houseNumber;
        ZipCode = zipCode;
        City = city;
        Country = country;
    }

    /// <summary>
    /// Street
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string Street { get; set; }

    /// <summary>
    /// House Number
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    [StringLength(10)]
    public string HouseNumber { get; set; }

    /// <summary>
    /// Zip Code
    /// </summary>
    [Required]
    [Range(10000, 99999)]
    public int ZipCode { get; set; }
    
    /// <summary>
    /// City
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string City { get; set; }
    
    /// <summary>
    /// Country
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    [StringLength(64)]
    public string Country { get; set; }
}

/// <summary>
/// Create Billing Address Data Transfer Object
/// </summary>
public class CreateBillingAddressDto : AddressTemplateDto
{
    /// <inheritdoc />
    public CreateBillingAddressDto(string street, string houseNumber, int zipCode, string city, string country) : base(street, houseNumber, zipCode, city, country)
    {
        Street = street;
        HouseNumber = houseNumber;
        ZipCode = zipCode;
        City = city;
        Country = country;
    }
}

/// <summary>
/// Create Shipping Address Data Transfer Object
/// </summary>
public class CreateShippingAddressDto : AddressTemplateDto
{
    /// <inheritdoc />
    public CreateShippingAddressDto(string street, string houseNumber, int zipCode, string city, string country) : base(street, houseNumber, zipCode, city, country)
    {
        Street = street;
        HouseNumber = houseNumber;
        ZipCode = zipCode;
        City = city;
        Country = country;
    }
}
/// <summary>
/// Create Address Data Transfer Object
/// </summary>
public class CreateAddressDto
{
    /// <summary>
    /// Shipping Address
    /// </summary>
    public CreateShippingAddressDto ShippingAddress { get; set; }
    /// <summary>
    /// Same as Shipping Address for Billing Address
    /// </summary>
    public bool SameAsShipping { get; set; }
    /// <summary>
    /// Billing Address
    /// </summary>
    public CreateBillingAddressDto? BillingAddress { get; set; }
    
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="shippingAddress"></param>
    /// <param name="sameAsShipping"></param>
    /// <param name="billingAddress"></param>
    public CreateAddressDto(CreateShippingAddressDto shippingAddress, bool sameAsShipping, CreateBillingAddressDto? billingAddress)
    {
        ShippingAddress = shippingAddress;
        SameAsShipping = sameAsShipping;
        BillingAddress = billingAddress;
    }
}

/// <summary>
/// Get Billing Address Data Transfer Object
/// </summary>
public class GetBillingAddressDto : AddressTemplateDto
{
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="street"></param>
    /// <param name="houseNumber"></param>
    /// <param name="zipCode"></param>
    /// <param name="city"></param>
    /// <param name="country"></param>
    public GetBillingAddressDto(string street, string houseNumber, int zipCode, string city, string country) : base(street, houseNumber, zipCode, city, country)
    {
        Street = street;
        HouseNumber = houseNumber;
        ZipCode = zipCode;
        City = city;
        Country = country;
    }
}

/// <summary>
/// Get Shipping Address Data Transfer Object
/// </summary>
public class GetShippingAddressDto : AddressTemplateDto
{
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="street"></param>
    /// <param name="houseNumber"></param>
    /// <param name="zipCode"></param>
    /// <param name="city"></param>
    /// <param name="country"></param>
    public GetShippingAddressDto(string street, string houseNumber, int zipCode, string city, string country) : base(street, houseNumber, zipCode, city, country)
    {
        Street = street;
        HouseNumber = houseNumber;
        ZipCode = zipCode;
        City = city;
        Country = country;
    }
}
/// <summary>
/// Get Address Data Transfer Object
/// </summary>
public class GetAddressDto
{
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="shippingAddress"></param>
    /// <param name="billingAddress"></param>
    public GetAddressDto(GetShippingAddressDto shippingAddress, GetBillingAddressDto billingAddress)
    {
        ShippingAddress = shippingAddress;
        BillingAddress = billingAddress;
    }

    /// <summary>
    /// Shipping Address
    /// </summary>
    public GetShippingAddressDto ShippingAddress { get; set; }
    
    /// <summary>
    /// Billing Address
    /// </summary>
    public GetBillingAddressDto BillingAddress { get; set; }
}