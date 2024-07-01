using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OrderProcessingAPI.Api.Catalogue.Models;

public class Product
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public required string Id { get; set; }

    [BsonElement("name")]
    public string? Name { get; set; }

    [BsonElement("description")]
    public string? Description { get; set; }

    [BsonElement("manufacturer")]
    public string? Manufacturer { get; set; }

    [BsonElement("category")]
    public string? Category { get; set; }

    [BsonElement("price")]
    public decimal Price { get; set; }

    [BsonElement("listedSince")]
    public DateTime ListedSince { get; set; }

    [BsonElement("listed")]
    public bool Listed { get; set; }

    [BsonElement("stock")]
    public int Stock { get; set; }

    [BsonElement("lastModified")]
    public DateTime LastModified { get; set; }

    [BsonElement("length")]
    public double Length { get; set; }

    [BsonElement("width")]
    public double Width { get; set; }

    [BsonElement("height")]
    public double Height { get; set; }

    [BsonElement("weight")]
    public double Weight { get; set; }
}