using System.Text.Json;

namespace CatalogAPI.Service;

using MongoDB.Driver;
using Microsoft.Extensions.Configuration;
using Models;

public class ProductService
{
    private readonly IMongoCollection<Product> _products;

    public ProductService(IConfiguration config)
    {
        var client = new MongoClient(config.GetSection("DBConnection:ConnectionString").Value);
        var database = client.GetDatabase(config.GetSection("DBConnection:DatabaseName").Value);
        _products = database.GetCollection<Product>(config.GetSection("DBConnection:ProductCollectionName").Value);
    }

    public IEnumerable<Product> Get(string? name, string? manufacturer, int? price, int? productId, bool listed = true)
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

        if (productId != null)
        {
            filter &= Builders<Product>.Filter.Eq("product_id", productId);
        }

        filter &= Builders<Product>.Filter.Eq("listed", listed);
        
        return _products.Find(filter).ToEnumerable();
    }
    
    public Product Create(string name, string? description, string? manufacturer, int? price)
    {
        var maxProductId = _products.AsQueryable().Max(p => p.ProductId);
        var exists = Get(name, manufacturer, price, null).Any();
        if (exists)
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
        var product = new Product(name, maxProductId+1)
        {
            Description = description,
            Manufacturer = manufacturer,
            Price = price,
            ListedSince = (DateTime.Now),
            Listed = true,
        };
        _products.InsertOne(product);
        return product;
    }
}