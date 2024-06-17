namespace OrderProcessingAPI.Models;

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

/// <summary>
/// Class for modelling ShoppingCart-Entity from database in the program
/// </summary>
public class ShoppingCart
{
    /// <summary>
    /// Id of shopping cart
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    
    /// <summary>
    /// User whose shopping cart this is
    /// </summary>
    [BsonElement("userId")]
    public required string UserId { get; set; }

    /// <summary>
    /// Items inside of this shopping cart
    /// <para>Every item is modeled by an instance of <see cref="CartItem"/></para>
    /// </summary>
    [BsonElement("items")]
    public List<CartItem> Items { get; set; } = new List<CartItem>();

    /// <summary>
    /// Total price of all items in the shopping cart
    /// <para>The price of every item is taken and multiplied by its quantity. The result will then be added
    /// to the total price</para>
    /// </summary>
    [BsonElement("total")]
    public decimal Total
    {
        get { return Items.Sum(item => item.Price * item.Quantity); }
    }

}

/// <summary>
/// Class for modelling a shopping cart item
/// </summary>
public class CartItem
{
    /// <summary>
    /// Product it of the shopping cart item
    /// </summary>
    [BsonElement("productId")]
    public required string ProductId { get; set; }
    
    /// <summary>
    /// Quantity of the product
    /// </summary>
    [BsonElement("quantity")]
    public int Quantity { get; set; }
    
    /// <summary>
    /// Size of the product, if applicable
    /// </summary>
    public string? Size { get; set; }
    
    /// <summary>
    /// Color of the product, if applicable
    /// </summary>
    public string? Color { get; set; }
    
    /// <summary>
    /// Single price of the product
    /// </summary>
    [BsonElement("price")]
    public decimal Price { get; set; }
}