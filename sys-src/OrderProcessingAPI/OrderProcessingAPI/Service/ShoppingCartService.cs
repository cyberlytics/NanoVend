using OrderProcessingAPI.Models;

namespace OrderProcessingAPI.Service;

using MongoDB.Driver;

/// <summary>
/// Service class for all logic in regard to shopping carts
/// </summary>
public class ShoppingCartService
{
    /// <summary>
    /// Database collection from mongoDB
    /// </summary>
    private readonly IMongoCollection<ShoppingCart> _shoppingCartCollection;

    /// <summary>
    /// Instantiates service and builds connection to database as defined in config
    /// </summary>
    /// <param name="config">Config file where details for database connection are stored</param> 
    public ShoppingCartService(IConfiguration config)
    {
        // setup connection to database
        var client = new MongoClient(config.GetSection("DBConnection:ConnectionString").Value);
        var database = client.GetDatabase(config.GetSection("DBConnection:DatabaseName").Value);
        // get shopping cart collection from mongoDB
        _shoppingCartCollection =
            database.GetCollection<ShoppingCart>(config.GetSection("DBConnection:ShoppingCartCollectionName").Value);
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
    /// Reads the shopping cart for the given id from the database
    /// </summary>
    /// <param name="cartId">Id of the shopping cart to be read</param>
    /// <returns>Shopping cart with the corresponding id</returns>
    public async Task<ShoppingCart> GetCartAsync(string cartId)
    {
        // filter to find the specified cart
        var filter = Builders<ShoppingCart>.Filter.Eq(cart => cart.Id, cartId);
        // return the found cart
        return await _shoppingCartCollection.Find(filter).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Adds an item to the shopping cart
    /// </summary>
    /// <param name="cartId">The id of the shopping cart to which the item should be added</param>
    /// <param name="newItem">The <see cref="CartItem"/> to be added to the shopping cart</param>
    public async Task AddItemToCart(string cartId, CartItem newItem)
    {
        // filter for the specific shopping cart
        var filter = Builders<ShoppingCart>.Filter.Eq(cart => cart.Id, cartId);
        
        // update-statement to create a new shopping cart item and update total price of shopping cart
        var update = Builders<ShoppingCart>.Update.Push(cart => cart.Items, newItem)
            .Inc(cart => cart.Total, newItem.Price * newItem.Quantity);
        
        // execute update statement to update database
        var result = await _shoppingCartCollection.UpdateOneAsync(filter, update);

        if (result.ModifiedCount == 0)
        {
            // TODO: error handling 
        }

    }
}