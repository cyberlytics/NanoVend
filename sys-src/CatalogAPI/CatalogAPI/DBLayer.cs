using CatalogAPI.Models;
using MongoDB.Driver;

namespace CatalogAPI;

//TODO: Remove reference to MongoDB.Driver in function parameters and return types
//TODO: Revisit documentation after implementing the upper TODO

public interface IDbLayer
{
    Task<List<Product>> Get(FilterDefinition<Product> filter);
    Task<Product> Create(Product product);
    Task<DeleteResult> Delete(FilterDefinition<Product> filter);
    Task<UpdateResult> Update(FilterDefinition<Product> filter, UpdateDefinition<Product> update);
}

public class DbLayer: IDbLayer
{
    
    /// <summary>
    /// Represents the MongoDB collection of products.
    /// </summary>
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
    
    /// <summary>
    /// Gets a list of products from the database for a given Filter
    /// </summary>
    /// <param name="filter">The filter the products need to fulfill to be returned</param>
    /// <returns>A list of products that match the filter</returns>
    public async Task<List<Product>> Get(FilterDefinition<Product> filter)
    {
        var result = await _products.FindAsync(filter);
        return result.ToList();
    }
    /// <summary>
    /// Inserts a given Product into the database
    /// </summary>
    /// <param name="product">The product to be inserted</param>
    /// <returns>The inserted product</returns>
    public async Task<Product> Create(Product product)
    {
        await _products.InsertOneAsync(product);
        return product;
    }
    /// <summary>
    /// Deletes a product from the database for a given filter
    /// </summary>
    /// <param name="filter">Definition of the products to be deleted</param>
    /// <returns>The delete result from the database operation</returns>
    public async Task<DeleteResult> Delete(FilterDefinition<Product> filter)
    {
        var result = await _products.DeleteOneAsync(filter);
        return result;
    }
    /// <summary>
    /// Updates a product in the database for a given filter and update
    /// </summary>
    /// <param name="filter">Definition of the products to be updated</param>
    /// <param name="update">New Values</param>
    /// <returns>The update result from the database operation</returns>
    public async Task<UpdateResult> Update(FilterDefinition<Product> filter, UpdateDefinition<Product> update)
    {
        var result = await _products.UpdateOneAsync(filter, update);
        return result;
    }
}