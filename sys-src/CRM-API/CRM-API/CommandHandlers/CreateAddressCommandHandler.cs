using CRM_API.Aggregates.AddressAggregates;
using CRM_API.EntityFramework;
using NV_CRM_Service.Commands;
using NV_CRM_Service.DataTransferObjects;

namespace NV_CRM_Service.CommandHandlers;


public interface ICreateAddressCommandHandler
{
    Task<GetAddressDTO> handle(CreateAddressCommand command, Guid userId);
}
public class CreateAddressCommandHandler : ICreateAddressCommandHandler
{
    private readonly AddressORM _addressService;
    public CreateAddressCommandHandler()
    {
        _addressService = new AddressORM(new ConfigurationBuilder().AddJsonFile("appsettings.json").Build());
    }
    public async Task<GetAddressDTO> handle(CreateAddressCommand command, Guid userId)
    {
        return await _addressService.CreateAddress(command, userId);
    }
}