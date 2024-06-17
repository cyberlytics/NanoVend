using MongoDB.Driver;
using OrderProcessingAPI.Models;

namespace OrderProcessingAPI.Service;

public class ShippingService : IShippingService
{

    private readonly IMongoCollection<ShippingOption> _shippingOptionCollection;

    public ShippingService(IMongoClient mongoClient, string databaseName, string collectionName)
    {
        var database = mongoClient.GetDatabase(databaseName);
        _shippingOptionCollection = database.GetCollection<ShippingOption>(collectionName);
    }
    
    public async Task<List<ShippingOption>> GetShippingOptions()
    {
        return await _shippingOptionCollection.Find(_ => true).ToListAsync();
    }

    public async Task AddShippingOption(ShippingOption newOption)
    {
        await _shippingOptionCollection.InsertOneAsync(newOption);
    }

    public async Task DeleteShippingOption(string optionId)
    {
        var deleteResult = await _shippingOptionCollection.DeleteOneAsync(option => option.Id == optionId);
        if (deleteResult.DeletedCount == 0)
        {
            throw new Exception("Shipping option not found.");
        }
    }

    public async Task ApplyShippingOption(int orderId, string shippingOptionId)
    {
        var option = await _shippingOptionCollection.Find(x => x.Id == shippingOptionId).FirstOrDefaultAsync();
        if (option == null)
        {
            throw new Exception("Shipping option not found.");
        }
        
        // TODO Apply shipping option to order
        
        throw new NotImplementedException();
    }
}