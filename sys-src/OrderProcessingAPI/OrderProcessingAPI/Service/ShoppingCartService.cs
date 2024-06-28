using OrderProcessingAPI.Api.Catalogue;
using OrderProcessingAPI.Models;

namespace OrderProcessingAPI.Service;

using MongoDB.Driver;

/// <summary>
/// Service class for all logic in regard to shopping carts
/// </summary>
public class ShoppingCartService : IShoppingCartService
{
    /// <summary>
    /// Database collection from mongoDB
    /// </summary>
    private readonly IMongoCollection<ShoppingCart> _shoppingCartCollection;

    /// <summary>
    /// Instantiates service and builds connection to database as defined by parameters
    /// </summary>
    /// <param name="mongoClient">MongoDB client</param>
    /// <param name="databaseName">Name of the database</param>
    /// <param name="collectionName">Name of the collection</param>
    public ShoppingCartService(IMongoClient mongoClient, string databaseName, string collectionName)
    {
        var database = mongoClient.GetDatabase(databaseName);
        _shoppingCartCollection = database.GetCollection<ShoppingCart>(collectionName);
    }
    
    /// <summary>
    /// Creates a shopping cart for the given userId
    /// </summary>
    /// <param name="userId">User to whom this shopping cart belongs to</param>
    /// <returns>The newly created shopping cart</returns>
    public async Task<ShoppingCart> CreateCartAsync(string userId)
    {
        var newCart = new ShoppingCart() { UserId = userId };
        await _shoppingCartCollection.InsertOneAsync(newCart);
        return newCart;
    }

    /// <summary>
    /// Reads the shopping cart for the given cartId from the database
    /// </summary>
    /// <param name="cartId">Id of the shopping cart to be read</param>
    /// <returns>Shopping cart with the corresponding id</returns>
    public async Task<ShoppingCart> GetCartByCartIdAsync(string cartId)
    {
        // filter to find the specified cart
        var filter = Builders<ShoppingCart>.Filter.Eq(cart => cart.Id, cartId);
        // return the found cart
        return await _shoppingCartCollection.Find(filter).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Reads the shopping cart for the given userId from the database
    /// </summary>
    /// <param name="userId">User to which this shopping cart belongs to</param>
    /// <returns>Shopping cart belonging to the corresponding user</returns>
    public async Task<ShoppingCart> GetCartByUserIdAsync(string userId)
    {
        // filter to find the specified cart
        var filter = Builders<ShoppingCart>.Filter.Eq(cart => cart.UserId, userId);
        // return the found cart
        return await _shoppingCartCollection.Find(filter).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Adds an item to the shopping cart
    /// </summary>
    /// <param name="cartId">The id of the shopping cart to which the item should be added</param>
    /// <param name="productId">The id of the product to be added to she shopping cart</param>
    /// <param name="quantity">The quantity of the product to be added</param>
    /// <exception cref="InvalidOperationException">If no shopping cart with the id was found</exception>
    public async Task AddItemToCart(string cartId, string productId, int quantity)
    {
        // create a new shopping cart item
        var cartItem = new CartItem
        {
            ProductId = productId,
            Quantity = quantity
        };
        
        // filter for the specific shopping cart
        var filter = Builders<ShoppingCart>.Filter.Eq(cart => cart.Id, cartId);
        
        // update-statement to create a new shopping cart item
        var update = Builders<ShoppingCart>.Update.Push(cart => cart.Items, cartItem);
        
        // execute update statement to update database
        var result = await _shoppingCartCollection.UpdateOneAsync(filter, update);

        if (result.ModifiedCount == 0)
        {
            throw new InvalidOperationException($"No shopping cart with ID {cartId} was found.");
        }
    }
    
    /// <summary>
    /// Removes the item with the specific item id from the shopping cart
    /// </summary>
    /// <param name="cartId">The id of the shopping cart from which the item should be removed</param>
    /// <param name="itemId">The id of the <see cref="CartItem"/> to be removed from the shopping cart </param>
    /// <exception cref="InvalidOperationException">If no item with id was found in the cart</exception>
    public async Task RemoveItemFromCart(string cartId, string itemId)
    {
        // filter for the specific shopping cart
        var filter = Builders<ShoppingCart>.Filter.Eq(cart => cart.Id, cartId);

        // update-statement to remove specific item from shopping cart
        var update = Builders<ShoppingCart>.Update.PullFilter(cart => cart.Items, item => item.ProductId == itemId);

        // execute update statement to update database
        var result = await _shoppingCartCollection.UpdateOneAsync(filter, update);
        
        if (result.ModifiedCount == 0)
        {
            throw new InvalidOperationException($"No item with ID {itemId} was found in cart {cartId}.");
        }
    }
    
    /// <summary>
    /// Updates the quantity of the item in the shopping cart. If the quantity is greater than 0, the new quantity will be set.
    /// In case the quantity is 0, the item will be removed from the shopping cart.
    /// </summary>
    /// <param name="cartId">The id of the shopping cart, in which the item is</param>
    /// <param name="itemId">The item whose quantity should be adjusted</param>
    /// <param name="newQuantity">The new quantity of the item</param>
    /// <exception cref="ArgumentException">If the quantity is set to less than 0</exception>
    /// <exception cref="InvalidOperationException">If no item with the id was found in the cart or
    /// no update was necessary</exception>
    public async Task UpdateItemQuantity(string cartId, string itemId, int newQuantity)
    {
        if (newQuantity < 0)
        {
            throw new ArgumentException("Quantity cannot be less than 0", nameof(newQuantity));
        }

        // filter for the specific shopping cart
        var filter = Builders<ShoppingCart>.Filter.Eq(c => c.Id, cartId);
        UpdateDefinition<ShoppingCart> update;

        if (newQuantity > 0)
        {
            // Update the quantity of the item if newQuantity is greater than 0
            update = Builders<ShoppingCart>.Update.Set(c => c.Items[-1].Quantity, newQuantity);
        }
        else
        {
            // Remove the item from the cart if newQuantity is 0
            update = Builders<ShoppingCart>.Update.PullFilter(c => c.Items, item => item.ProductId == itemId);
        }
        
        // execute update statement to update database
        var result = await _shoppingCartCollection.UpdateOneAsync(filter, update);

        if (result.ModifiedCount == 0)
        {
            throw new InvalidOperationException($"No item with ID {itemId} found in cart {cartId}, or no update was necessary.");
        }
    }
    
    /// <summary>
    /// Clears the shopping cart by removing all items from it
    /// </summary>
    /// <param name="cartId">The id of the shopping cart that should be cleared</param>
    /// <exception cref="InvalidOperationException">If no shopping cart with the id was found</exception>
    public async Task ClearCart(string cartId)
    {
        // filter for the specific shopping cart
        var filter = Builders<ShoppingCart>.Filter.Eq(cart => cart.Id, cartId);
        // update-statement to clear the shopping cart
        var update = Builders<ShoppingCart>.Update.Set(cart => cart.Items, new List<CartItem>());
    
        var result = await _shoppingCartCollection.UpdateOneAsync(filter, update);
    
        if (result.ModifiedCount == 0)
        {
            throw new InvalidOperationException($"No shopping cart with ID {cartId} was found to clear.");
        }
    }

    /// <summary>
    /// Calculates the total price of all products in the shopping cart.
    /// </summary>
    /// <param name="cartId">The cart on which the calculation is based on</param>
    /// <param name="productPrices">Dictionary with the up-to-date prices of the products.
    /// For getting the prices see <see cref="CatalogueApiClient.GetProductPrices"/>/></param>
    /// <returns></returns>
    /// <exception cref="KeyNotFoundException">If no shopping cart with the corresponding Id was found</exception>
    public async Task<decimal> GetShoppingCartTotalPrice(string cartId, Dictionary<string, decimal> productPrices)
    {
        // find the shopping cart with the given id
        var shoppingCart = await _shoppingCartCollection.Find(cart => cart.Id == cartId).FirstOrDefaultAsync();
        if (shoppingCart == null)
        {
            throw new KeyNotFoundException($"No shopping cart with ID {cartId} was found.");
        }

        decimal totalPrice = 0;
        // calculate the total price of the items the shopping cart
        foreach (var item in shoppingCart.Items)
        {
            if (productPrices.TryGetValue(item.ProductId, out var price))
            {
                totalPrice += price * item.Quantity;
            }
        }

        return totalPrice;
    }
}