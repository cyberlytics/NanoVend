using OrderProcessingAPI.Models;

namespace OrderProcessingAPI.Service;

public interface IOrderService
{
    Task<string> CreateOrder(Order newOrder);
    Task<Order> GetOrderById(string orderId);
    public Task ApplyShippingOption(int orderId, string shippingOptionId);
}