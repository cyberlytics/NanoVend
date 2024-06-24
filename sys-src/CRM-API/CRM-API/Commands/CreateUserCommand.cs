using NV_CRM_Service.DataTransferObjects;

namespace NV_CRM_Service.Commands;

public class CreateUserCommand
{
    public Guid Id { get; }
    public CreateUserDTO Dto { get; }

    public CreateUserCommand(Guid id, CreateUserDTO dto)
    {
        Id = id;
        Dto = dto;
    }
    
    public CreateUserCommand(CreateUserDTO dto)
    {
        Id = Guid.NewGuid();
        Dto = dto;
    }
}