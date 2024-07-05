namespace CRM_API.Aggregates.AddressAggregates;

/// <summary>
/// Billing Address
/// </summary>
public class BillingAddress : AddressTemplate
{
    /// <inheritdoc />
    public BillingAddress(string street, string houseNumber, int zipCode, string city, string country) : base(street, houseNumber, zipCode, city, country)
    {
        Street = street;
        HouseNumber = houseNumber;
        ZipCode = zipCode;
        City = city;
        Country = country;
    }
}