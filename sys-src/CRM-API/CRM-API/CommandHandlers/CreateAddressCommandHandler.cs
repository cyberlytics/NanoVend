using CRM_API.Aggregates.AddressAggregates;
using CRM_API.EntityFramework;
using NV_CRM_Service.Commands;
using NV_CRM_Service.DataTransferObjects;

namespace NV_CRM_Service.CommandHandlers;

public interface ICreateAddressCommandHandler
{
    Task<GetAddressDto> Handle(CreateAddressCommand command);
}

public class CreateAddressCommandHandler : ICreateAddressCommandHandler
{
    private readonly AddressOrm _addressService;

    public CreateAddressCommandHandler(AddressOrm addressService)
    {
        _addressService = addressService;
    }

    public async Task<GetAddressDto> Handle(CreateAddressCommand command)
    {
        return await _addressService.CreateAddress(command);
    }
}