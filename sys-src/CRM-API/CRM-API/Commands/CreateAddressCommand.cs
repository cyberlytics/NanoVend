using NV_CRM_Service.Aggregates;
using NV_CRM_Service.DataTransferObjects;

namespace NV_CRM_Service.Commands;

public class CreateAddressCommand
{
    public Guid Id { get; }
    public Guid UserId { get; }
    public CreateAddressDto Dto { get; }
    
    public CreateAddressCommand(CreateAddressDto dto, LoginSession session)
    {
        Id = Guid.NewGuid();
        UserId = session.UserId;
        Dto = dto;
    }
}