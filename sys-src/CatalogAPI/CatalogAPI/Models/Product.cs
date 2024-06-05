using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CatalogAPI.Models;

public class Product
{
    public Product(string name, int productId)
    {
        Name = name;
        ProductId = productId;
    }
    
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("name")] public string Name { get; set; }
    [BsonElement("description")] public string? Description { get; set; }
    [BsonElement("manufacturer")] public string? Manufacturer { get; set; }
    [BsonElement("price")] public int? Price { get; set; }
    [BsonElement("product_id")] public int ProductId { get; set; } 
    [BsonElement("listed_since")] public DateTime ListedSince { get; set; }
    [BsonElement("listed")] public bool Listed { get; set; }
}