using OrderProcessingAPI.Models;

namespace OrderProcessingAPI.Service;

public interface IShoppingCartService
{
    Task<ShoppingCart> CreateCartAsync(string userId);
    Task<ShoppingCart> GetCartByCartIdAsync(string cartId);
    Task<ShoppingCart> GetCartByUserIdAsync(string userId);
    Task AddItemToCart(string cartId, string productId, int quantity);
    Task RemoveItemFromCart(string cartId, string productId);
    Task UpdateItemQuantity(string cartId, string productId, int quantity);
    Task ClearCart(string cartId);
    Task<decimal> GetShoppingCartTotalPrice(string cartId, Dictionary<string, decimal> productPrices);
}