using CatalogAPI.DBLayer;
using CatalogAPI.Parameters;
using MongoDB.Bson;

namespace CatalogAPI.Service;

using MongoDB.Driver;
using Microsoft.Extensions.Configuration;
using Models;
/// <summary>
/// Handles the business logic for products
/// </summary>
public interface IProductService
{
    Task<Product> CreateProductAsync(Product product);
    Task<Product> GetProductAsync(string id);
    Task<List<Product>> GetProductsAsync(ProductSearchParameter productParameters);
    Task<bool> RemoveProductAsync(string id);
    Task<Product> UpdateProductAsync(string id, ProductUpdateParameter product);
    Task<bool> UpdateStockAsync(string id, uint stock);
}
public class ProductService: IProductService
{
    private readonly IDbLayer _products;

    public ProductService(IConfiguration config)
    {
        _products = new MongoDbLayer(config);
    }
    
    public ProductService(IDbLayer dbLayer)
    {
        _products = dbLayer;
    }
    /// <summary>
    /// Converts a string to an ObjectId
    /// </summary>
    /// <param name="id">String to be converted</param>
    /// <returns>The ObjectId generated from the input string</returns>
    /// <exception cref="InvalidOperationException">Thrown if the string is not convertable</exception>
    private static ObjectId ParseObjectId(string id)
    {
        bool canParse = ObjectId.TryParse(id, out var objectId);
        if (!canParse)
        {
            throw new InvalidOperationException("Invalid id");
        }
        return objectId;
    }
    
    /// <summary>
    /// Get a list of products that match the given filters
    /// </summary>
    /// <param name="productParameters">Parameter object that contains the values to be filterd on</param>
    /// <returns>A list of products that match every filter</returns>
    /// <exception cref="InvalidOperationException">Thrown if MinPrice is bigger then MaxPrice</exception>
    public async Task<List<Product>> GetProductsAsync(ProductSearchParameter productParameters)
    {
        var filter = Builders<Product>.Filter.Empty;
        if (productParameters.Name != null)
        {
            filter &= Builders<Product>.Filter.Eq("name", productParameters.Name);
        }
        if (productParameters.Manufacturer != null)
        {
            filter &= Builders<Product>.Filter.Eq("manufacturer", productParameters.Manufacturer);
        }
        if (productParameters.Category != null)
        {
            filter &= Builders<Product>.Filter.Eq("category", productParameters.Category);
        }
        if (productParameters.Listed != null)
        {
            filter &= Builders<Product>.Filter.Eq("listed", productParameters.Listed);
        }
        // TODO: Enable contains search for name, manufacturer, category, description
        if (productParameters.Description != null)
        {
            var filterString = ".*" + productParameters.Description + ".*";
            filter &= Builders<Product>.Filter.Regex("description", filterString);
        }
        if (productParameters.IsValidPriceRange())
        {
            if(productParameters.MaxPrice != 0 && productParameters.MaxPrice != null)
            {
                filter &= Builders<Product>.Filter.Lte("price", productParameters.MaxPrice);
            }
            if(productParameters.MinPrice != null)
            {
                filter &= Builders<Product>.Filter.Gte("price", productParameters.MinPrice);
            }
        }
        else
        {
            throw new InvalidOperationException("Invalid price range");
        }
        var result = await _products.Get(filter);
        return result;
    }
    /// <summary>
    /// Get one product by its id
    /// </summary>
    /// <param name="id">The id to be matched</param>
    /// <returns>The product assigned to the id</returns>
    /// <exception cref="InvalidOperationException">Thrown if no product is found</exception>
    public async Task<Product> GetProductAsync(string id)
    {
        var objectId = ParseObjectId(id);
        var filter = Builders<Product>.Filter.Eq("_id", objectId);
        var result = await _products.Get(filter);
        return result.FirstOrDefault() ?? throw new InvalidOperationException("Product not found");
    }
    /// <summary>
    /// Creates a new product in the database
    /// </summary>
    /// <param name="product">The product to be created</param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException">Thrown if the product already exists</exception>
    public async Task<Product> CreateProductAsync(Product product)
    {
        // Check if the product already exists in the database
        var result = await GetProductsAsync(new ProductSearchParameter(){Name = product.Name, Manufacturer = product.Manufacturer, Category = product.Category});
        if (result !=null && result.Any())
        {
            throw new InvalidOperationException("Product already exists");
        }
        // automatically set the listedSince to the current date and set listed to true
        product.ListedSince = DateTime.Now;
        if (product.Stock <= 0)
        {
            product.Listed = false;
        }
        product.LastModified = null;
        // insert the product into the database
        await _products.Create(product);
        // return the product
        return product;
    }
    /// <summary>
    /// Removes one product from the db by its id
    /// </summary>
    /// <param name="id">The id of the product to be deleted</param>
    /// <returns>True if the delete was successful</returns>
    /// <exception cref="KeyNotFoundException">Thrown when there is no product with the given id</exception>
    public async Task<bool> RemoveProductAsync(string id)
    {
        var objectId = ParseObjectId(id);
        var filter = Builders<Product>.Filter.Eq("_id", objectId);
        var result = await _products.Get(filter);
        if (result.FirstOrDefault() == null || !result.Any())
        {
            throw new KeyNotFoundException("Product not found");
        }
        var deleteResult = await _products.Delete(filter);
        return deleteResult is {IsAcknowledged: true, DeletedCount: > 0};
    }
    /// <summary>
    /// Update one Product by its id
    /// </summary>
    /// <param name="id">Id of the product to be updated</param>
    /// <param name="productUpdate">Parameter object that contains the values to be updated</param>
    /// <returns>The updated product</returns>
    /// <exception cref="InvalidOperationException"></exception>
    public async Task<Product> UpdateProductAsync(string id, ProductUpdateParameter productUpdate)
    {
        var objectId = ParseObjectId(id);
        var filter = Builders<Product>.Filter.Eq("_id", objectId);
        
        var result = await _products.Update(filter,productUpdate.GetDefinition());
        
        var newProduct = await _products.Get(filter);
        
        if(result is { IsAcknowledged: true, ModifiedCount: > 0 })
        {
            return newProduct.FirstOrDefault() ?? throw new InvalidOperationException("Product not found");
        }
        throw new InvalidOperationException("Product could not be updated");
    }

    /// <summary>
    /// Updates the stock of a product by its id
    /// </summary>
    /// <param name="id">Id of the product to be updated</param>
    /// <param name="stock">New amount in stock</param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public async Task<bool> UpdateStockAsync(string id, uint stock)
    {
        var objectId = ParseObjectId(id);
        var filter = Builders<Product>.Filter.Eq("_id", objectId);
        
        var update = Builders<Product>.Update.Set("stock", stock);
        var result = await _products.Update(filter, update);
        return (result is { IsAcknowledged: true, ModifiedCount: > 0 });
    }
}