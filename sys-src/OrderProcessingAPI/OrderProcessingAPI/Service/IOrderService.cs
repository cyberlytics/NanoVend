using OrderProcessingAPI.Models;
using OrderProcessingAPI.Models.Dtos;

namespace OrderProcessingAPI.Service;

public interface IOrderService
{
    Task<Order> CreateOrderFromCartAsync(string cartId, string shippingOptionId);
    Task<Order> GetOrderById(string orderId);
    Task ApplyShippingOption(string orderId, string shippingOptionId);
    Task UpdateOrderStatus(string orderId, OrderStatus newStatus);
    Task<OrderDetailDto> GetOrderDetails(string orderId);
    Task<DateTime> EstimateDeliveryDate(string orderId);
}