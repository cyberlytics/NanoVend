using MongoDB.Bson;

namespace CatalogAPI.Service;

using MongoDB.Driver;
using Microsoft.Extensions.Configuration;
using Models;

public interface IProductService
{
    Task<Product> CreateProductAsync(Product product);
    Task<Product> GetProductAsync(string id);
    Task<List<Product>> GetProductsAsync(ProductParameter productParameters);
    Task<Product> RemoveProductAsync(string id);
    Task<Product> UpdateProductAsync(string id, ProductUpdateParameter product);
    Task<Product> UpdateStockAsync(string id, uint stock);
}
public class ProductService: IProductService
{
    private readonly IDbLayer _products;

    public ProductService(IConfiguration config)
    {
        _products = new DbLayer(config);
    }
    
    public ProductService(IDbLayer dbLayer)
    {
        _products = dbLayer;
    }
    
    public async Task<List<Product>> GetProductsAsync(ProductParameter productParameters)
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
            filter &= Builders<Product>.Filter.Regex("description", productParameters.Description);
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
    
    public async Task<Product> GetProductAsync(string id)
    {
        var objectId = ParseObjectId(id);
        var filter = Builders<Product>.Filter.Eq("_id", objectId);
        var result = await _products.Get(filter);
        return result.FirstOrDefault() ?? throw new InvalidOperationException("Product not found");
    }
    
    public async Task<Product> CreateProductAsync(Product product)
    {
        var result = await GetProductsAsync(new ProductParameter(){Name = product.Name, Manufacturer = product.Manufacturer, MinPrice = product.Price, MaxPrice = product.Price});
        if (result !=null && result.Any())
        {
            throw new InvalidOperationException("Product already exists");
        }
        product.ListedSince = DateTime.Now;
        product.Listed = true;
        await _products.Create(product);
        return product;
    }
    
    public async Task<Product> RemoveProductAsync(string id)
    {
        var objectId = ParseObjectId(id);
        var filter = Builders<Product>.Filter.Eq("_id", objectId);
        var result = await _products.Get(filter);
        if (result.FirstOrDefault() == null || !result.Any())
        {
            throw new KeyNotFoundException("Product not found");
        }
        var deleteResult = await _products.Delete(filter);
        if(deleteResult is {IsAcknowledged: true, DeletedCount: > 0})
        {
            return result.FirstOrDefault() ?? throw new KeyNotFoundException("Product not found");
        }
        throw new InvalidOperationException("Product could not be deleted");
    }

    private static ObjectId ParseObjectId(string id)
    {
        bool canParse = ObjectId.TryParse(id, out var objectId);
        if (!canParse)
        {
            throw new InvalidOperationException("Invalid id");
        }
        return objectId;
    }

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
    
    public async Task<Product> UpdateStockAsync(string id, uint stock)
    {
        var objectId = ParseObjectId(id);
        var filter = Builders<Product>.Filter.Eq("_id", objectId);
        var update = Builders<Product>.Update.Set("stock", stock);
        var result = await _products.Update(filter, update);
        var newProduct = await _products.Get(filter);
        if(result is { IsAcknowledged: true, ModifiedCount: > 0 })
        {
            return newProduct.FirstOrDefault() ?? throw new InvalidOperationException("Product not found");
        }
        throw new InvalidOperationException("Product could not be updated");
    }
}