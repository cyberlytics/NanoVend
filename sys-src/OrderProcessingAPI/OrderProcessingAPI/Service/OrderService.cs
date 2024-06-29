using MongoDB.Driver;
using OrderProcessingAPI.Models;

namespace OrderProcessingAPI.Service;

public class OrderService : IOrderService
{
    private readonly IMongoCollection<Order> _orderCollection;
    private readonly IShoppingCartService _shoppingCartService;
    private readonly IShippingService _shippingService;


    public OrderService(IMongoClient mongoClient, string databaseName, string collectionName, IShoppingCartService shoppingCartService, IShippingService shippingService)
    {
        var database = mongoClient.GetDatabase(databaseName);
        _orderCollection = database.GetCollection<Order>(collectionName);
        _shoppingCartService = shoppingCartService;
        _shippingService = shippingService;
    }

    public async Task<Order> CreateOrderFromCartAsync(string cartId, string shippingOptionId)
    {
        // Retrieve the shopping cart
        var shoppingCart = await _shoppingCartService.GetCartByCartIdAsync(cartId);
        if (shoppingCart == null)
        {
            throw new KeyNotFoundException($"No shopping cart with ID {cartId} was found.");
        }

        // Check if shipping option exists
        var shippingOptions = await _shippingService.GetShippingOptions();
        var shippingOption = shippingOptions.Find(option => option.Id == shippingOptionId);
        if (shippingOption == null)
        {
            throw new KeyNotFoundException($"No shipping option with ID {shippingOptionId} was found.");
        }

        // Create the order
        var order = new Order
        {
            CustomerId = shoppingCart.UserId,
            Items = shoppingCart.Items,
            ShippingOptionId = shippingOptionId,
            Status = OrderStatus.Pending,
            OrderDate = DateTime.UtcNow
        };

        // Insert the order into the database
        await _orderCollection.InsertOneAsync(order);
        return order;
    }
    
    public async Task<Order> GetOrderById(string orderId)
    {
        var order = await _orderCollection.Find(o => o.Id == orderId).FirstOrDefaultAsync();
        if (order == null)
            throw new KeyNotFoundException("Order not found with id: " + orderId);
        return order;
    }

    public async Task ApplyShippingOption(string orderId, string shippingOptionId)
    {
        // Retrieve the order by ID
        var filter = Builders<Order>.Filter.Eq(order => order.Id, orderId);
        var order = await _orderCollection.Find(filter).FirstOrDefaultAsync();
        if (order == null)
        {
            throw new KeyNotFoundException($"No order with ID {orderId} was found.");
        }

        // Check if shipping option exists
        var shippingOptions = await _shippingService.GetShippingOptions();
        var shippingOption = shippingOptions.Find(option => option.Id == shippingOptionId);
        if (shippingOption == null)
        {
            throw new KeyNotFoundException($"No shipping option with ID {shippingOptionId} was found.");
        }

        // Update the order with the new shipping option
        var update = Builders<Order>.Update.Set(o => o.ShippingOptionId, shippingOptionId);

        var updateResult = await _orderCollection.UpdateOneAsync(filter, update);
        if (updateResult.ModifiedCount == 0)
        {
            throw new InvalidOperationException($"Failed to apply shipping option to order with ID {orderId}.");
        }
    }
}