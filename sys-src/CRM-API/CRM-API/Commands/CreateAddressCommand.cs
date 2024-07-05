using CRM_API.Aggregates.UserAggregates;
using CRM_API.DataTransferObjects;

namespace CRM_API.Commands;

/// <summary>
/// Create Address Command
/// </summary>
public class CreateAddressCommand
{
    /// <summary>
    /// Id of the Command
    /// </summary>
    public Guid Id { get; }
    /// <summary>
    /// User Id
    /// </summary>
    public Guid UserId { get; }
    /// <summary>
    /// Data Transfer Object
    /// </summary>
    public CreateAddressDto Dto { get; }
    
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="session"></param>
    public CreateAddressCommand(CreateAddressDto dto, LoginSession session)
    {
        Id = Guid.NewGuid();
        UserId = session.UserId;
        Dto = dto;
    }
}