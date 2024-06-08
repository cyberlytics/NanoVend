namespace CatalogAPI.Service;

using MongoDB.Driver;
using Microsoft.Extensions.Configuration;
using Models;

public interface IProductService
{
    Task<Product> CreateProductAsync(Product product);
    Task<Product> CreateProductAsync(string name, string? description, string? manufacturer, int? price);
    Task<List<Product>> GetProductsAsync(string? name, string? manufacturer, int? price, bool listed = true);
    Task<Product> GetProductAsync(string id);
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

    public async Task<List<Product>> GetProductsAsync(string? name, string? manufacturer, int? price, bool listed = true)
    {
        var filter = Builders<Product>.Filter.Empty;
        if (name != null)
        {
            filter &= Builders<Product>.Filter.Eq("name", name);
        }
        if (manufacturer != null)
        {
            filter &= Builders<Product>.Filter.Eq("manufacturer", manufacturer);
        }
        if (price != null)
        {
            filter &= Builders<Product>.Filter.Eq("price", price);
        }

        filter &= Builders<Product>.Filter.Eq("listed", listed);

        var result = await _products.Get(filter);
        return result;
    }
    
    public async Task<Product> CreateProductAsync(string name, string? description, string? manufacturer, int? price)
    {
        var result = await GetProductsAsync(name, manufacturer, price);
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
        var result = await GetProductsAsync(product.Name, product.Manufacturer, product.Price);
        if (result !=null && result.Any())
        {
            throw new InvalidOperationException("Product already exists");
        }
        product.ListedSince = DateTime.Now;
        product.Listed = true;
        await _products.Create(product);
        return product;
    }
    
    public async Task<Product> GetProductAsync(string id)
    {
        var filter = Builders<Product>.Filter.Eq("_id", id);
        var result = await _products.Get(filter);
        return result.FirstOrDefault() ?? throw new InvalidOperationException("Product not found");
    }
}