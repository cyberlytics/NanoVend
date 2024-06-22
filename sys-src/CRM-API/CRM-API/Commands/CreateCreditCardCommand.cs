using System.ComponentModel.DataAnnotations;
using NV_CRM_Service.Aggregates;
using NV_CRM_Service.DataTransferObjects;

namespace NV_CRM_Service.Commands;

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
    
    /// <summary>
    /// Default constructor
    /// </summary>
    public CreateCreditCardCommand()
    {
    }
}