using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OrderProcessingAPI.Models;

public class ShippingOption
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("name")]
    public string? Name { get; set; }
    [BsonElement("price")]
    public double Price { get; set; }
    [BsonElement("deliveryDays")]
    public int DeliveryDays { get; set; }
}