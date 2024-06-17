namespace CRM_API.Aggregates.AddressAggregates;

public class AddressTemplate
{
    private string street;

    private string houseNumber;

    private int zipCode;

    private string city;

    private string country;

    public string Street
    {
        get
        {
            return street;
        }
        set
        {
            street = value;
        }
    }

    public string HouseNumber 
    {
        get
        {
            return houseNumber;
        }
        set
        {
            houseNumber = value;
        }
    }

    public int ZipCode 
    {
        get
        {
            return zipCode;
        }
        set
        {
            zipCode = value;
        }
    }
    
    public string City 
    {
        get
        {
            return city;
        }
        set
        {
            city = value;
        }
    }
    
    public string Country 
    {
        get
        {
            return country;
        }
        set
        {
            country = value;
        }
    }
}