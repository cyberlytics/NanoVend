using MongoDB.Driver;
using OrderProcessingAPI.Models;

namespace OrderProcessingAPI.Service;

public class OrderService : IOrderService
{
    private readonly IMongoCollection<Order> _orderCollection;

    public OrderService(IMongoClient mongoClient, string databaseName, string collectionName)
    {
        var database = mongoClient.GetDatabase(databaseName);
        _orderCollection = database.GetCollection<Order>(collectionName);
    }

    public async Task<string> CreateOrder(Order newOrder)
    {
        if (newOrder == null)
            throw new ArgumentNullException(nameof(newOrder), "New order must not be null");

        await _orderCollection.InsertOneAsync(newOrder);
        return newOrder.Id ?? string.Empty; // Return ID of newly created order
    }

    public async Task<Order> GetOrderById(string orderId)
    {
        var order = await _orderCollection.Find(o => o.Id == orderId).FirstOrDefaultAsync();
        if (order == null)
            throw new KeyNotFoundException("Order not found with id: " + orderId);
        return order;
    }

    public Task ApplyShippingOption(int orderId, string shippingOptionId)
    {
        throw new NotImplementedException();
    }
}