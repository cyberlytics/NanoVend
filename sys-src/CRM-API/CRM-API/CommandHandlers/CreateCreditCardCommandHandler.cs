using CRM_API.Aggregates.PaymentAggregates;
using CRM_API.EntityFramework;
using NV_CRM_Service.Commands;

namespace NV_CRM_Service.CommandHandlers;

public interface ICreateCreditCardCommandHandler
{
    public Task<Guid> Handle(CreateCreditCardCommand command);
}

public class CreateCreditCardCommandHandler: ICreateCreditCardCommandHandler
{
    private readonly PaymentOrm _creditCardService;
    
    public CreateCreditCardCommandHandler(PaymentOrm creditCardService)
    {
        _creditCardService = creditCardService;
    }
    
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
        var creditCard = new CreditCard
        {
            Id = command.Id,
            UserId = command.UserId,
            CardType = command.Dto.CardType,
            CardNumber = command.Dto.CardNumber,
            CardHolderName = command.Dto.CardHolder,
            ExpirationDate = command.Dto.ExpiryMonth + "/" + command.Dto.ExpiryYear,
            Cvc = command.Dto.Cvc,
        };
        
        var ret = await _creditCardService.Add(creditCard);
        return ret;
    }
}