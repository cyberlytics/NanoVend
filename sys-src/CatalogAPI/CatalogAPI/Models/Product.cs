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
    public string? Name { get; init; }
    [BsonElement("description")] public string? Description { get; set; }
    [BsonElement("manufacturer")] public string? Manufacturer { get; set; }
    [BsonElement("category")] public string? Category { get; set; }
    [BsonElement("price")] 
    [Range(0, uint.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public uint? Price { get; set; }
    [BsonElement("listed_since")] public DateTime ListedSince { get; set; }
    [BsonElement("listed")] public bool Listed { get; set; }
    [BsonElement("stock")] public uint Stock { get; set; }
    [BsonElement("last_modified")] public DateTime? LastModified { get; set; }
    [BsonElement("length")] public uint? Length { get; set; }
    [BsonElement("width")] public uint? Width { get; set; }
    [BsonElement("height")] public uint? Height { get; set; }
    [BsonElement("weight")] public uint? Weight { get; set; }
}

public class GetProduct : Product
{
}
public class CreateProduct : Product
{
}