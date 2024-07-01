using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OrderProcessingAPI.Models;

public class ShippingOption
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("name")]
    public required string Name { get; set; }
    [BsonElement("price")]
    public required decimal Price { get; set; }
    [BsonElement("deliveryDays")]
    public required int DeliveryDays { get; set; }
}