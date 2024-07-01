using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CatalogAPI.Models;
/// <summary>
/// Representation of a product in the database
/// </summary>
public class Product
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)] public string? Id { get; init; }
    [BsonElement("name")] 
    [Required(ErrorMessage = "Name is required")] public string? Name { get; init; }
    [BsonElement("description")] 
    [Required(ErrorMessage = "Description is required")] public string? Description { get; init; }
    [BsonElement("manufacturer")] 
    [Required(ErrorMessage = "Manufacturer is required")]public string? Manufacturer { get; init; }
    [BsonElement("category")] 
    [Required(ErrorMessage = "Category is required")]public string? Category { get; init; }
    [BsonElement("price")] 
    [Required(ErrorMessage = "Price is required")]public uint? Price { get; init; }
    [BsonElement("listed_since")] public DateTime ListedSince { get; set; }
    [BsonElement("listed")] public bool Listed { get; set; }
    [BsonElement("stock")] public uint Stock { get; set; }
    [BsonElement("last_modified")] 
    [BsonDefaultValue(null)]public DateTime? LastModified { get; set; }
    [BsonElement("length")] public uint? Length { get; init; }
    [BsonElement("width")] public uint? Width { get; init; }
    [BsonElement("height")] public uint? Height { get; init; }
    [BsonElement("weight")] public uint? Weight { get; init; }
}

public class GetProduct : Product
{
}
public class CreateProduct : Product
{
}