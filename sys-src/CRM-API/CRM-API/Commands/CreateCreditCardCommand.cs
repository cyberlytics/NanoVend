using System.ComponentModel.DataAnnotations;
using CRM_API.Aggregates.UserAggregates;
using CRM_API.DataTransferObjects;

namespace CRM_API.Commands;

/// <summary>
/// Create Credit Card Command
/// </summary>
public class CreateCreditCardCommand
{
    /// <summary>
    /// Id
    /// </summary>
    [Required]
    public Guid Id { get; init;}
    /// <summary>
    /// User Id
    /// </summary>
    public Guid UserId { get; init; }
    /// <summary>
    /// Data Transfer Object
    /// </summary>
    public CreateCreditCardDto Dto { get; init; }
    
    /// <summary>
    /// Constructor for the CreateCreditCardCommand
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="session"></param>
    public CreateCreditCardCommand(CreateCreditCardDto dto, LoginSession session)
    {
        Id = Guid.NewGuid();
        UserId = session.UserId;
        Dto = dto;
    }
}