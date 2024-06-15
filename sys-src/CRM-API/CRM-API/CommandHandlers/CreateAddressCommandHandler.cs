using NV_CRM_Service.Commands;
using NV_CRM_Service.DataTransferObjects;

namespace NV_CRM_Service.CommandHandlers;


public interface ICreateAddressCommandHandler
{
    Task<CreateAddressCommand> handle(CreateAddressCommand command, Guid userId);
}
public class CreateAddressCommandHandler
{
    public async Task<CreateAddressCommand> handle(CreateAddressCommand command, Guid userId)
    {
        throw new NotImplementedException();
    }
}