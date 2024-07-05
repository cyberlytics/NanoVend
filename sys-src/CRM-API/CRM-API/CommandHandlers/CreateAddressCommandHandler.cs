using CRM_API.Commands;
using CRM_API.DataTransferObjects;
using CRM_API.EntityFramework;

namespace CRM_API.CommandHandlers;

/// <summary>
/// Create Address Command Handler
/// </summary>
public interface ICreateAddressCommandHandler
{
    /// <summary>
    /// Handler methode
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    Task<GetAddressDto> Handle(CreateAddressCommand command);
}

/// <summary>
/// Create Address Command Handler
/// </summary>
public class CreateAddressCommandHandler : ICreateAddressCommandHandler
{
    private readonly AddressOrm _addressService;

    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="addressService"></param>
    public CreateAddressCommandHandler(AddressOrm addressService)
    {
        _addressService = addressService;
    }

    /// <summary>
    /// Handler methode
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    public async Task<GetAddressDto> Handle(CreateAddressCommand command)
    {
        return await _addressService.CreateAddress(command);
    }
}