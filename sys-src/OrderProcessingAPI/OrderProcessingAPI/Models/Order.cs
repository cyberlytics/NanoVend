using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OrderProcessingAPI.Models;

public class Order
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("items")]
    public List<CartItem> Items { get; set; }

    [BsonElement("customerId")]
    public required string CustomerId { get; set; }

    [BsonElement("shippingOptionId")]
    public required string ShippingOptionId { get; set; }

    [BsonElement("orderDate")]
    public DateTime OrderDate { get; set; }

    [BsonElement("status")]
    public OrderStatus Status { get; set; }
}