using CRM_API.DataTransferObjects;

namespace CRM_API.Commands;

/// <summary>
/// Create User Command 
/// </summary>
public class CreateUserCommand
{
    /// <summary>
    /// Id
    /// </summary>
    public Guid Id { get; }
    /// <summary>
    /// Data Transfer Object
    /// </summary>
    public CreateUserDto Dto { get; }

    /// <summary>
    /// Constructor for the CreateUserCommand
    /// </summary>
    /// <param name="id"></param>
    /// <param name="dto"></param>
    public CreateUserCommand(Guid id, CreateUserDto dto)
    {
        Id = id;
        Dto = dto;
    }
    
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="dto"></param>
    public CreateUserCommand(CreateUserDto dto)
    {
        Id = Guid.NewGuid();
        Dto = dto;
    }
}