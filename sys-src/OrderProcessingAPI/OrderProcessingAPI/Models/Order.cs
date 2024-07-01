using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using OrderProcessingAPI.Api.Catalogue.Models;

namespace OrderProcessingAPI.Models;

public class Order
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("items")]
    public List<OrderProduct>? Items { get; set; }

    [BsonElement("customerId")]
    public required string CustomerId { get; set; }

    [BsonElement("shippingOption")]
    public required ShippingOption ShippingOption { get; set; }

    [BsonElement("orderDate")]
    public DateTime OrderDate { get; set; }

    [BsonElement("status")]
    public OrderStatus Status { get; set; }
    
    [BsonElement("totalPrice")]
    public decimal TotalPrice { get; set; }
}

public class OrderProduct : Product
{
    [BsonElement("quantity")]
    public int Quantity { get; set; }
}