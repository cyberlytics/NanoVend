using CatalogAPI.Models;
using MongoDB.Driver;

namespace CatalogAPI;

public interface IDbLayer
{
    Task<List<Product>> Get(FilterDefinition<Product> filter);
    Task<Product> Create(Product product);
    Task<DeleteResult> Delete(FilterDefinition<Product> filter);
    Task<UpdateResult> Update(FilterDefinition<Product> filter, UpdateDefinition<Product> update);
}

public class DbLayer: IDbLayer
{
    private readonly IMongoCollection<Product> _products;
    
    public DbLayer(IConfiguration config)
    {
        var client = new MongoClient(config.GetSection("DBConnection:ConnectionString").Value);
        var database = client.GetDatabase(config.GetSection("DBConnection:DatabaseName").Value);
        _products = database.GetCollection<Product>(config.GetSection("DBConnection:ProductCollectionName").Value);
    }
    public DbLayer(IMongoClient client, string databaseName, string collectionName)
    {
        var database = client.GetDatabase(databaseName);
        _products = database.GetCollection<Product>(collectionName);
    }
        
    public async Task<List<Product>> Get(FilterDefinition<Product> filter)
    {
        var result = await _products.FindAsync(filter);
        return result.ToList();
    }
    
    public async Task<Product> Create(Product product)
    {
        await _products.InsertOneAsync(product);
        return product;
    }
    
    public async Task<DeleteResult> Delete(FilterDefinition<Product> filter)
    {
        var result = await _products.DeleteOneAsync(filter);
        return result;
    }
    
    public async Task<UpdateResult> Update(FilterDefinition<Product> filter, UpdateDefinition<Product> update)
    {
        var result = await _products.UpdateOneAsync(filter, update);
        return result;
    }
}