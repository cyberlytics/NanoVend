namespace CRM_API.Aggregates.AddressAggregates;

public class AddressTemplate
{
    private string _street = null!;

    private string _houseNumber;

    private int _zipCode;

    private string _city;

    private string _country;

    public string Street
    {
        get
        {
            return _street;
        }
        set
        {
            _street = value;
        }
    }

    public string HouseNumber 
    {
        get
        {
            return _houseNumber;
        }
        set
        {
            _houseNumber = value;
        }
    }

    public int ZipCode 
    {
        get
        {
            return _zipCode;
        }
        set
        {
            _zipCode = value;
        }
    }
    
    public string City 
    {
        get
        {
            return _city;
        }
        set
        {
            _city = value;
        }
    }
    
    public string Country 
    {
        get
        {
            return _country;
        }
        set
        {
            _country = value;
        }
    }
}