using CRM_API.Aggregates.AddressAggregates;
using MongoDB.Driver;
using NV_CRM_Service.Commands;
using NV_CRM_Service.DataTransferObjects;

namespace CRM_API.EntityFramework;

public class AddressORM
{
    private readonly IMongoCollection<Address> _addresses;
    
    public AddressORM(IConfiguration config)
    {
        var client = new MongoClient(config.GetSection("DBConnection:ConnectionString").Value);
        var database = client.GetDatabase(config.GetSection("DBConnection:DatabaseName").Value);
        _addresses = database.GetCollection<Address>(config.GetSection("DBConnection:AddressCollectionName").Value);
    }
    
    public virtual async Task<GetAddressDTO> CreateAddress(CreateAddressCommand command, Guid userId)
    {
        var shippingAddress = new ShippingAddress()
        {
            Street = command.Dto.ShippingAddress.Street,
            HouseNumber = command.Dto.ShippingAddress.HouseNumber,
            ZipCode = command.Dto.ShippingAddress.ZipCode,
            City = command.Dto.ShippingAddress.City,
            Country = command.Dto.ShippingAddress.Country
        };
        var billingAddress = new BillingAddress();
        if(command.Dto.sameAsShipping)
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
        var address = new Address()
        {
            Id = command.Id,
            UserId = userId,
            ShippingAddress = shippingAddress,
            BillingAddress = billingAddress, 
            CreatedAt = DateTime.Now
        };
        await _addresses.InsertOneAsync(address);
        var getAddress = new GetAddressDTO()
        {
            ShippingAddress = new GetShippingAddressDTO()
            {
                Street = address.ShippingAddress.Street,
                HouseNumber = address.ShippingAddress.HouseNumber,
                ZipCode = address.ShippingAddress.ZipCode,
                City = address.ShippingAddress.City,
                Country = address.ShippingAddress.Country
            },
            BillingAddress = new GetBillingAddressDTO()
            {
                Street = address.BillingAddress.Street,
                HouseNumber = address.BillingAddress.HouseNumber,
                ZipCode = address.BillingAddress.ZipCode,
                City = address.BillingAddress.City,
                Country = address.BillingAddress.Country
            }
        };
        return getAddress;
    }
}