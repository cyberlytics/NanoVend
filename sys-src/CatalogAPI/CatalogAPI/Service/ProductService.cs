using MongoDB.Bson;

namespace CatalogAPI.Service;

using MongoDB.Driver;
using Microsoft.Extensions.Configuration;
using Models;

public interface IProductService
{
    Task<Product> CreateProductAsync(Product product);
    Task<Product> CreateProductAsync(string name, string? description, string? manufacturer, uint? price);
    Task<Product> GetProductAsync(string id);
    Task<List<Product>> GetProductsAsync(ProductParameter productParameters);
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
        bool canParse = ObjectId.TryParse(id, out var objectId);
        if (!canParse)
        {
            throw new InvalidOperationException("Invalid id");
        }
        var filter = Builders<Product>.Filter.Eq("_id", objectId);
        var result = await _products.Get(filter);
        return result.FirstOrDefault() ?? throw new InvalidOperationException("Product not found");
    }
    
    public async Task<Product> CreateProductAsync(string name, string? description, string? manufacturer, uint? price)
    {
        //var result = await GetProductsAsync(name, manufacturer, price);
        var result = await GetProductsAsync(new ProductParameter()
            { Name = name, Manufacturer = manufacturer, MinPrice = price, MaxPrice = price });
        if (result !=null && result.Any())
        {
            throw new InvalidOperationException("Product already exists");
        }
        if(price<=0)
        {
            throw new InvalidOperationException("Price must be greater than 0");
        }

        if(string.IsNullOrEmpty(name))
        {
            throw new InvalidOperationException("Name cannot be empty");
        }
        var product = new Product()
        {
            Name = name,
            Description = description,
            Manufacturer = manufacturer,
            Price = price,
            ListedSince = (DateTime.Now),
            Listed = true,
        };
        await _products.Create(product);
        return product;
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
}