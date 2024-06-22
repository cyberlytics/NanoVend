using CRM_API.Aggregates.AddressAggregates;
using CRM_API.Aggregates.PaymentAggregates;
using MongoDB.Driver;

namespace CRM_API.EntityFramework;

public class PaymentOrm
{
    private readonly IMongoCollection<CreditCard> _creditCards;
    
    public PaymentOrm(IConfiguration config)
    {
        var client = new MongoClient(config.GetSection("DBConnection:ConnectionString").Value);
        var database = client.GetDatabase(config.GetSection("DBConnection:DatabaseName").Value);
        _creditCards = database.GetCollection<CreditCard>(config.GetSection("DBConnection:CreditCardCollectionName").Value);
    }
    
    public virtual async Task<Guid> Add(CreditCard creditCard)
    {
        await _creditCards.InsertOneAsync(creditCard);
        return  creditCard.UserId;
    }
}