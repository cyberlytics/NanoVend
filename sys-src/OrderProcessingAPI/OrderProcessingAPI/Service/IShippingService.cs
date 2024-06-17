using OrderProcessingAPI.Models;

namespace OrderProcessingAPI.Service;

public interface IShippingService
{
    public Task<List<ShippingOption>> GetShippingOptions();
    public Task AddShippingOption(ShippingOption newOption);
    public Task DeleteShippingOption(string optionId);
    public Task ApplyShippingOption(int orderId, string shippingOptionId);
}