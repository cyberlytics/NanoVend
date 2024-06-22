using NV_CRM_Service.DataTransferObjects;

namespace NV_CRM_Service.Commands;

public class CreateUserCommand
{
    public Guid Id { get; }
    public CreateUserDto Dto { get; }

    public CreateUserCommand(Guid id, CreateUserDto dto)
    {
        Id = id;
        Dto = dto;
    }
    
    public CreateUserCommand(CreateUserDto dto)
    {
        Id = Guid.NewGuid();
        Dto = dto;
    }
}