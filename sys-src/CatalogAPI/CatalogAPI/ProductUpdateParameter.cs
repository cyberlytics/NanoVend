using CatalogAPI.Models;
using MongoDB.Driver;

namespace CatalogAPI;

public class ProductUpdateParameter 
{
    public int? Price { get; set; }
    public string? Manufacturer { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Category { get; set; }
    public bool? Listed { get; set; }

    public UpdateDefinition<Product> GetDefinition()
    {
        var update = Builders<Product>.Update.Set("lastModified", DateTime.Now);
        var updateList = new List<UpdateDefinition<Product>>();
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
        update = Builders<Product>.Update.Combine(updateList);

        return update;
    }
}