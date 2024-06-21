using MongoDB.Driver;
using OrderProcessingAPI.Models;

namespace OrderProcessingAPI.Service;

public class ShippingService : IShippingService
{

    /// <summary>
    /// Database collection from mongoDB
    /// </summary>
    private readonly IMongoCollection<ShippingOption> _shippingOptionCollection;

    /// <summary>
    /// Instantiates service and builds connection to database as defined by parameters
    /// </summary>
    /// <param name="mongoClient">MongoDB client</param>
    /// <param name="databaseName">Name of the database</param>
    /// <param name="collectionName">Name of the collection</param>
    public ShippingService(IMongoClient mongoClient, string databaseName, string collectionName)
    {
        var database = mongoClient.GetDatabase(databaseName);
        _shippingOptionCollection = database.GetCollection<ShippingOption>(collectionName);
    }
    
    /// <summary>
    /// Gets all shipping options from the database
    /// </summary>
    /// <returns>A list containing all shipping option from the database</returns>
    public async Task<List<ShippingOption>> GetShippingOptions()
    {
        return await _shippingOptionCollection.Find(_ => true).ToListAsync();
    }

    /// <summary>
    /// Creates a new shipping option in the database
    /// </summary>
    /// <param name="newOption">The new option to be created</param>
    public async Task AddShippingOption(ShippingOption newOption)
    {
        await _shippingOptionCollection.InsertOneAsync(newOption);
    }

    /// <summary>
    /// Deletes a shipping option from the database
    /// </summary>
    /// <param name="optionId">The id of the option to be deleted</param>
    /// <exception cref="Exception">In case no corresponding shipping option is found</exception>
    public async Task DeleteShippingOption(string optionId)
    {
        var deleteResult = await _shippingOptionCollection.DeleteOneAsync(option => option.Id == optionId);
        if (deleteResult.DeletedCount == 0)
        {
            throw new Exception("Shipping option not found.");
        }
    }
}