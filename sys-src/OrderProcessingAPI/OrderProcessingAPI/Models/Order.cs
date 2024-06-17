using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OrderProcessingAPI.Models;

public class Order
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("items")]
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();

    [BsonElement("customerId")]
    public required string CustomerId { get; set; }

    [BsonElement("shippingOptionId")]
    public int ShippingOptionId { get; set; }

    [BsonElement("orderDate")]
    public DateTime OrderDate { get; set; }

    [BsonElement("totalPrice")]
    public double TotalPrice { get; set; }

    [BsonElement("status")]
    public OrderStatus Status { get; set; }
}

public class OrderItem
{
    [BsonElement("productId")]
    public required string ProductId { get; set; }

    [BsonElement("quantity")]
    public int Quantity { get; set; }

    [BsonElement("price")]
    public double Price { get; set; }
}