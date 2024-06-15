using NV_CRM_Service.Aggregates;
using NV_CRM_Service.DataTransferObjects;

namespace NV_CRM_Service.Commands;

public class CreateAddressCommand
{
    public Guid Id { get; }
    public Guid UserId { get; }
    public CreateAddressDTO Dto { get; }
    
    public CreateAddressCommand(CreateAddressDTO dto, LoginSession session)
    {
        Id = Guid.NewGuid();
        UserId = session.UserId;
        Dto = dto;
    }
}