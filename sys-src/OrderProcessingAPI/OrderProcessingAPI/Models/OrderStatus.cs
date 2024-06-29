namespace OrderProcessingAPI.Models;

public enum OrderStatus
{
    InCreation,
    Pending,
    Shipped,
    Delivered,
    Cancelled
}