using CRM_API.Aggregates.AddressAggregates;
using CRM_API.Commands;
using CRM_API.DataTransferObjects;
using MongoDB.Driver;

namespace CRM_API.EntityFramework;

/// <summary>
/// Address ORM
/// </summary>
public class AddressOrm
{
    private readonly IMongoCollection<Address> _addresses;
    
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="config"></param>
    public AddressOrm(IConfiguration config)
    {
        var client = new MongoClient(config.GetSection("DBConnection:ConnectionString").Value);
        var database = client.GetDatabase(config.GetSection("DBConnection:DatabaseName").Value);
        _addresses = database.GetCollection<Address>(config.GetSection("DBConnection:AddressCollectionName").Value);
    }
    
    /// <summary>
    /// Create Address
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    public virtual async Task<GetAddressDto> CreateAddress(CreateAddressCommand command)
    {
        var shippingAddress = new ShippingAddress(command.Dto.ShippingAddress.Street,
            command.Dto.ShippingAddress.HouseNumber, command.Dto.ShippingAddress.ZipCode,
            command.Dto.ShippingAddress.City, command.Dto.ShippingAddress.Country);
        var billingAddress = new BillingAddress(command.Dto.BillingAddress!.Street,
            command.Dto.BillingAddress.HouseNumber, command.Dto.BillingAddress.ZipCode,
            command.Dto.BillingAddress.City, command.Dto.BillingAddress.Country);
        if(command.Dto.SameAsShipping)
        {
            billingAddress.City =  shippingAddress.City;
            billingAddress.Country = shippingAddress.Country;
            billingAddress.HouseNumber = shippingAddress.HouseNumber;
            billingAddress.Street = shippingAddress.Street;
            billingAddress.ZipCode = shippingAddress.ZipCode;
        }
        else
        {
            billingAddress.City = command.Dto.BillingAddress.City;
            billingAddress.Country = command.Dto.BillingAddress.Country;
            billingAddress.HouseNumber = command.Dto.BillingAddress.HouseNumber;
            billingAddress.Street = command.Dto.BillingAddress.Street;
            billingAddress.ZipCode = command.Dto.BillingAddress.ZipCode;
        }
        var address = new Address(command.Id, command.UserId, shippingAddress, billingAddress, DateTime.Now);
        await _addresses.InsertOneAsync(address);
        var getAddress = new GetAddressDto(
            new GetShippingAddressDto(address.ShippingAddress.Street, address.ShippingAddress.HouseNumber,
                address.ShippingAddress.ZipCode, address.ShippingAddress.City, address.ShippingAddress.Country),
            new GetBillingAddressDto(address.BillingAddress.Street, address.BillingAddress.HouseNumber,
                address.BillingAddress.ZipCode, address.BillingAddress.City, address.BillingAddress.Country));
        return getAddress;
    }
    
    /// <summary>
    /// Get Address
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public virtual async Task<List<GetAddressDto>> GetAddress(Guid userId)
    {
        var addresses = await _addresses.Find(a => a.UserId == userId).ToListAsync();
        if (addresses.Count == 0)
        {
            return null!;
        }
        var getAddresses = new List<GetAddressDto>();
        foreach (var address in addresses)
        {
            var getAddress = new GetAddressDto(
                new GetShippingAddressDto(address.ShippingAddress.Street, address.ShippingAddress.HouseNumber,
                    address.ShippingAddress.ZipCode, address.ShippingAddress.City, address.ShippingAddress.Country),
                new GetBillingAddressDto(address.BillingAddress.Street, address.BillingAddress.HouseNumber,
                    address.BillingAddress.ZipCode, address.BillingAddress.City, address.BillingAddress.Country));
            getAddresses.Add(getAddress);
        }

        return getAddresses;
    }
}