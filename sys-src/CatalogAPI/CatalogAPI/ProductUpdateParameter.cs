using CatalogAPI.Models;
using MongoDB.Driver;

namespace CatalogAPI;

public class ProductUpdateParameter 
{
    public int? Price { get; init; }
    public string? Manufacturer { get; init; }
    public string? Name { get; init; }
    public string? Description { get; init; }
    public string? Category { get; init; }
    public bool? Listed { get; init; }
    public uint? Stock { get; init; }
    public uint? Length { get; init; }
    public uint? Width { get; init; }
    public uint? Height { get; init; }
    public uint? Weight { get; init; }

    public UpdateDefinition<Product> GetDefinition()
    {
        var update = Builders<Product>.Update.Set("lastModified", DateTime.Now);
        var updateList = new List<UpdateDefinition<Product>>();
        updateList.Add(update);
        if (Price != null)
        {
            updateList.Add(Builders<Product>.Update.Set("price", Price));
        }
        if (Manufacturer != null)
        {
            updateList.Add(Builders<Product>.Update.Set("manufacturer", Manufacturer));
        }
        if (Name != null)
        {
            updateList.Add(Builders<Product>.Update.Set("name", Name));
        }
        if (Category != null)
        {
            updateList.Add(Builders<Product>.Update.Set("category", Category));
        }
        if (Listed != null)
        {
            updateList.Add(Builders<Product>.Update.Set("listed", Listed));
        }
        if (Description != null)
        {
            updateList.Add(Builders<Product>.Update.Set("description", Description));
        }
        if (Stock != null)
        {
            updateList.Add(Builders<Product>.Update.Set("stock", Stock));
        }
        if (Length != null)
        {
            updateList.Add(Builders<Product>.Update.Set("length", Length));
        }
        if (Width != null)
        {
            updateList.Add(Builders<Product>.Update.Set("width", Width));
        }
        if (Height != null)
        {
            updateList.Add(Builders<Product>.Update.Set("height", Height));
        }
        if (Weight != null)
        {
            updateList.Add(Builders<Product>.Update.Set("weight", Weight));
        }
        update = Builders<Product>.Update.Combine(updateList);

        return update;
    }
}