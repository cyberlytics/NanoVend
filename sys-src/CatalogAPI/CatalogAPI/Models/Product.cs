using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CatalogAPI.Models;

public class Product
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("name")] 
    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; }
    [BsonElement("description")] public string? Description { get; set; }
    [BsonElement("manufacturer")] public string? Manufacturer { get; set; }
    [BsonElement("category")] public string? Category { get; set; }
    [BsonElement("price")] 
    [Range(0, int.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public int? Price { get; set; }
    //[BsonElement("product_id")] public int ProductId { get; set; } 
    [BsonElement("listed_since")] public DateTime ListedSince { get; set; }
    [BsonElement("listed")] public bool Listed { get; set; }
}

public class GetProduct : Product
{
}
public class CreateProduct : Product
{
}