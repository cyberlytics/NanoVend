using MongoDB.Driver;
using OrderProcessingAPI.Api.Catalogue;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Models.Dtos;

namespace OrderProcessingAPI.Service;

public class OrderService : IOrderService
{
    /// <summary>
    /// Database collection from MongoDB
    /// </summary>
    private readonly IMongoCollection<Order> _orderCollection;
    private readonly IShoppingCartService _shoppingCartService;
    private readonly IShippingService _shippingService;
    private readonly ICatalogueApiClient _catalogueApiClient;

    /// <summary>
    /// Instantiates service, builds database connection and initializes needed services
    /// </summary>
    /// <param name="mongoClient">MongoDB Client</param>
    /// <param name="databaseName">Name of the database</param>
    /// <param name="collectionName">Name of the collection</param>
    /// <param name="shoppingCartService">Instance of shoppingcart service</param>
    /// <param name="shippingService">Instance of shipping service</param>
    /// <param name="catalogueApiClient">Instance of the api client for catalogue</param>
    public OrderService(IMongoClient mongoClient, string databaseName, string collectionName, IShoppingCartService shoppingCartService, IShippingService shippingService, ICatalogueApiClient catalogueApiClient)
    {
        var database = mongoClient.GetDatabase(databaseName);
        _orderCollection = database.GetCollection<Order>(collectionName);
        _shoppingCartService = shoppingCartService;
        _shippingService = shippingService;
        _catalogueApiClient = catalogueApiClient;
    }

    /// <summary>
    /// Created a new order based on the items in the shopping cart and the selected shipping option
    /// </summary>
    /// <param name="cartId">Id of the cart whose items are used for creating the order</param>
    /// <param name="shippingOptionId">Id of the shipping option to be used for this order</param>
    /// <returns>The newly instantiated order object</returns>
    /// <exception cref="KeyNotFoundException">In case no cart or shipping option with the respective id is found</exception>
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
        
        // Retrieve product details for each item in the cart
        var productIds = shoppingCart.Items.Select(i => i.ProductId).Distinct();
        var products = await _catalogueApiClient.GetProductDetailsForIds(productIds);

        // Match the products with the items in the cart and instantiate corresponding OrderProduct objects
        var orderItems = shoppingCart.Items.Select(cartItem =>
        {
            var product = products.First(p => p.Id == cartItem.ProductId);
            return new OrderProduct
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Quantity = cartItem.Quantity,
                Description = product.Description,
                Manufacturer = product.Manufacturer,
                Category = product.Category,
                ListedSince = product.ListedSince,
                Listed = product.Listed,
                Stock = product.Stock,
                LastModified = product.LastModified,
                Length = product.Length,
                Width = product.Width,
                Height = product.Height,
                Weight = product.Weight
            };
        }).ToList();

        // Calculate total price of the order based on the products and the shipping option
        var totalPrice = orderItems.Sum(item => item.Price * item.Quantity) + shippingOption.Price;
        
        // Create the order
        var order = new Order
        {
            CustomerId = shoppingCart.UserId,
            Items = orderItems,
            ShippingOption = shippingOption,
            Status = OrderStatus.Pending,
            OrderDate = DateTime.UtcNow,
            TotalPrice = totalPrice
        };

        // Insert the order into the database
        await _orderCollection.InsertOneAsync(order);
        return order;
    }
    
    /// <summary>
    /// Gets the order with the corresponding id
    /// </summary>
    /// <param name="orderId">Id of the order</param>
    /// <returns>The order with the corresponding id</returns>
    /// <exception cref="KeyNotFoundException">In case no order with the id is found</exception>
    public async Task<Order> GetOrderById(string orderId)
    {
        var order = await _orderCollection.Find(o => o.Id == orderId).FirstOrDefaultAsync();
        if (order == null)
            throw new KeyNotFoundException("Order not found with id: " + orderId);
        return order;
    }

    /// <summary>
    /// Applies the shipping option with the corresponding id to the order with the corresponding id
    /// </summary>
    /// <param name="orderId">The id of the order whose shipping option is to be changed</param>
    /// <param name="shippingOptionId">The id of the new shipping option</param>
    /// <exception cref="KeyNotFoundException">In case no order or shipping option with the respective id is found</exception>
    /// <exception cref="InvalidOperationException">If the database update failed for whatever reason</exception>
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
        var update = Builders<Order>.Update.Set(o => o.ShippingOption, shippingOption);

        var updateResult = await _orderCollection.UpdateOneAsync(filter, update);
        if (updateResult.ModifiedCount == 0)
        {
            throw new InvalidOperationException($"Failed to apply shipping option to order with ID {orderId}.");
        }
    }

    /// <summary>
    /// Updates the status of the order with the corresponding id
    /// </summary>
    /// <param name="orderId">The id of the order whose status is to be updated</param>
    /// <param name="newStatus">The new status to be set on the order</param>
    /// <exception cref="InvalidOperationException">In case the database update fails for whatever reason</exception>
    public async Task UpdateOrderStatus(string orderId, OrderStatus newStatus)
    {
        var filter = Builders<Order>.Filter.Eq(order => order.Id, orderId);
        var update = Builders<Order>.Update.Set(order => order.Status, newStatus);

        var updateResult = await _orderCollection.UpdateOneAsync(filter, update);
        if (updateResult.ModifiedCount == 0)
        {
            throw new InvalidOperationException($"Failed to update the status of order with ID {orderId}.");
        }
    }
    
    /// <summary>
    /// Gets detailed information about the order, the products and their prices. Also includes the total price with shipping cost.
    /// </summary>
    /// <param name="orderId">Id of the order</param>
    /// <returns><see cref="OrderDetailDto"/> containing details (<see cref="ProductDetailDto"/>) for all products and other miscellaneous details</returns>
    /// <exception cref="KeyNotFoundException">If no order with the id was found</exception>
    /// <exception cref="InvalidOperationException">If there are no items in the order (this should not be able to happen)</exception>
    public async Task<OrderDetailDto> GetOrderDetails(string orderId)
    {
        // Retrieve the order by ID
        var filter = Builders<Order>.Filter.Eq(order => order.Id, orderId);
        var order = await _orderCollection.Find(filter).FirstOrDefaultAsync();
        if (order == null)
        {
            throw new KeyNotFoundException($"No order with ID {orderId} was found.");
        }

        // Create the order detail object
        var orderDetail = new OrderDetailDto
        {
            OrderId = order.Id,
            UserId = order.CustomerId,
            // Create product detail objects for all products in the order
            Items = (order.Items ?? throw new InvalidOperationException()).Select(item => new ProductDetailDto
            {
                Id = item.Id,
                Name = item.Name,
                Price = item.Price,
                Quantity = item.Quantity,
                TotalPrice = item.Price * item.Quantity
            }).ToList(),
            ShippingCost = order.ShippingOption.Price,
            TotalPrice = order.TotalPrice
        };
        return orderDetail;
    }
    
    /// <summary>
    /// Estimates the delivery date of the given order. Accounts for shipping option and stock availability.
    /// </summary>
    /// <param name="orderId">Id of the order</param>
    /// <returns>The estimated delivery date as a <see cref="DateTime"/> object</returns>
    /// <exception cref="KeyNotFoundException">If no order with the id was found</exception>
    /// <exception cref="InvalidOperationException">If there are no items in the order (this should not be able to happen)</exception>
    public async Task<DateTime> EstimateDeliveryDate(string orderId)
    {
        // Retrieve the order by ID
        var filter = Builders<Order>.Filter.Eq(order => order.Id, orderId);
        var order = await _orderCollection.Find(filter).FirstOrDefaultAsync();
        if (order == null)
        {
            throw new KeyNotFoundException($"No order with ID {orderId} was found.");
        }

        // Check if all items are in stock
        var isInStock = (order.Items ?? throw new InvalidOperationException()).All(item => item.Quantity <= item.Stock);
        
        // Calculate the estimated delivery date
        var additionalDays = isInStock ? 0 : 14;
        var estimatedDeliveryDate = DateTime.UtcNow.AddDays(order.ShippingOption.DeliveryDays + additionalDays);

        return estimatedDeliveryDate;
    }
}