using OrderProcessingAPI.Models;

namespace OrderProcessingAPI.Service;

public interface IOrderService
{
    Task<Order> CreateOrderFromCartAsync(string cartId, string shippingOptionId);
    Task<Order> GetOrderById(string orderId);
    public Task ApplyShippingOption(string orderId, string shippingOptionId);
}