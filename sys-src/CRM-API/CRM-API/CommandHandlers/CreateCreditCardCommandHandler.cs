using CRM_API.Aggregates.PaymentAggregates;
using CRM_API.Commands;
using CRM_API.EntityFramework;

namespace CRM_API.CommandHandlers;

/// <summary>
/// Create Credit Card Command Handler
/// </summary>
public interface ICreateCreditCardCommandHandler
{
    /// <summary>
    /// Handler methode
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    public Task<Guid> Handle(CreateCreditCardCommand command);
}

/// <summary>
/// Create Credit Card Command Handler
/// </summary>
public class CreateCreditCardCommandHandler: ICreateCreditCardCommandHandler
{
    private readonly PaymentOrm _creditCardService;
    
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="creditCardService"></param>
    public CreateCreditCardCommandHandler(PaymentOrm creditCardService)
    {
        _creditCardService = creditCardService;
    }
    
    /// <summary>
    /// Handler methode
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public async Task<Guid> Handle(CreateCreditCardCommand command)
    {
        if (command.Dto.ExpiryYear < DateTime.Now.Year)
        {
            throw new Exception("Credit card is expired");
        }
        else if(command.Dto.ExpiryYear == DateTime.Now.Year && command.Dto.ExpiryMonth < DateTime.Now.Month)
        {
            throw new Exception("Credit card is expired");
        }
        else if (command.Dto.CardNumber.Length != 16)
        {
            throw new Exception("Invalid card number");
        }
        else if (command.Dto.Cvc.Length != 3)
        {
            throw new Exception("Invalid CVV");
        }
        var creditCard = new CreditCard(command.Id,
            command.UserId,
            command.Dto.CardType,
            command.Dto.CardNumber,
            command.Dto.CardHolder,
            command.Dto.ExpiryMonth + "/" + command.Dto.ExpiryYear,
            command.Dto.Cvc)
        {
            
        };
        
        var ret = await _creditCardService.Add(creditCard);
        return ret;
    }
}