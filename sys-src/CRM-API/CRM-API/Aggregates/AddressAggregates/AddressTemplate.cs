namespace CRM_API.Aggregates.AddressAggregates;

/// <summary>
/// Address Template for the Address Aggregates
/// </summary>
public abstract class AddressTemplate
{
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="street"></param>
    /// <param name="houseNumber"></param>
    /// <param name="zipCode"></param>
    /// <param name="city"></param>
    /// <param name="country"></param>
    public AddressTemplate(string street, string houseNumber, int zipCode, string city, string country)
    {
        Street = street;
        HouseNumber = houseNumber;
        ZipCode = zipCode;
        City = city;
        Country = country;
    }

    /// <summary>
    /// Street property
    /// </summary>
    public string Street { get; set; }

    /// <summary>
    /// House Number property
    /// </summary>
    public string HouseNumber { get; set; }

    /// <summary>
    /// Zip Code property
    /// </summary>
    public int ZipCode { get; set; }

    /// <summary>
    /// City Name property
    /// </summary>
    public string City { get; set; }

    /// <summary>
    /// Country Name property
    /// </summary>
    public string Country { get; set; }
}