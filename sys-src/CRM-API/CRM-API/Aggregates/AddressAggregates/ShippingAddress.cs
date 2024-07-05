namespace CRM_API.Aggregates.AddressAggregates;

/// <summary>
/// Shipping Address
/// </summary>
public class ShippingAddress : AddressTemplate
{
    /// <inheritdoc />
    public ShippingAddress(string street, string houseNumber, int zipCode, string city, string country) : base(street, houseNumber, zipCode, city, country)
    {
        Street = street;
        HouseNumber = houseNumber;
        ZipCode = zipCode;
        City = city;
        Country = country;
    }
}