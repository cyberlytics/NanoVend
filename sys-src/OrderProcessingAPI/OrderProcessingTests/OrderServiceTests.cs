using MongoDB.Driver;
using Moq;
using OrderProcessingAPI.Api.Catalogue;
using OrderProcessingAPI.Api.Catalogue.Models;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Service;

namespace OrderProcessingTests;

[TestFixture]
public class OrderServiceTests
{
    private Mock<IShoppingCartService> _mockShoppingCartService;
    private Mock<IShippingService> _mockShippingService;
    private Mock<ICatalogueApiClient> _mockCatalogueApiClient;
    private Mock<IMongoCollection<Order>> _mockOrderCollection;
    private OrderService _orderService;

    [SetUp]
    public void SetUp()
    {
        _mockShoppingCartService = new Mock<IShoppingCartService>();
        _mockShippingService = new Mock<IShippingService>();
        _mockCatalogueApiClient = new Mock<ICatalogueApiClient>();
        _mockOrderCollection = new Mock<IMongoCollection<Order>>();

        var mockClient = new Mock<IMongoClient>();
        var mockDatabase = new Mock<IMongoDatabase>();
        mockClient.Setup(c => c.GetDatabase(It.IsAny<string>(), null)).Returns(mockDatabase.Object);
        mockDatabase.Setup(d => d.GetCollection<Order>(It.IsAny<string>(), null)).Returns(_mockOrderCollection.Object);

        _orderService = new OrderService(mockClient.Object, "testDatabase", "orders", _mockShoppingCartService.Object, _mockShippingService.Object, _mockCatalogueApiClient.Object);
    }

    [Test]
    public async Task CreateOrderFromCartAsync_ShouldCreateOrderSuccessfully()
    {
        const string cartId = "testCartId";
        const string shippingOptionId = "testShippingOptionId";
        var shoppingCart = new ShoppingCart
        {
            Id = cartId,
            UserId = "testUserId",
            Items =
            [
                new CartItem { ProductId = "product1", Quantity = 2 },
                new CartItem { ProductId = "product2", Quantity = 3 }
            ]
        };
        var shippingOptions = new List<ShippingOption>
        {
            new() { Id = "testShippingOptionId", Name = "test", Price = 5, DeliveryDays = 3 }
        };
        var products = new List<Product>
        {
            new() { Id = "product1", Name = "Product 1", Price = 10, Stock = 5 },
            new() { Id = "product2", Name = "Product 2", Price = 20, Stock = 5 }
        };

        _mockShoppingCartService.Setup(s => s.GetCartByCartIdAsync(cartId)).ReturnsAsync(shoppingCart);
        _mockShippingService.Setup(s => s.GetShippingOptions()).ReturnsAsync(shippingOptions);
        _mockCatalogueApiClient.Setup(c => c.GetProductDetailsForIds(It.IsAny<IEnumerable<string>>())).ReturnsAsync(products);
        
        var order = await _orderService.CreateOrderFromCartAsync(cartId, shippingOptionId);
        
        Assert.That(order, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(order.CustomerId, Is.EqualTo(shoppingCart.UserId));
            if (order.Items != null) Assert.That(order.Items, Has.Count.EqualTo(2));
            Assert.That(order.ShippingOption.Price, Is.EqualTo(shippingOptions.First().Price));
            Assert.That(order.TotalPrice, Is.EqualTo(85));
        });
        _mockOrderCollection.Verify(c => c.InsertOneAsync(order, null, default), Times.Once);
    }

    [Test]
    public void CreateOrderFromCartAsync_ShouldThrowKeyNotFoundException_WhenCartNotFound()
    {
        const string cartId = "testCartId";
        const string shippingOptionId = "testShippingOptionId";
        _mockShoppingCartService.Setup(s => s.GetCartByCartIdAsync(cartId)).ReturnsAsync((ShoppingCart)null!);
        
        var ex = Assert.ThrowsAsync<KeyNotFoundException>(() => _orderService.CreateOrderFromCartAsync(cartId, shippingOptionId));
        Assert.That(ex.Message, Is.EqualTo($"No shopping cart with ID {cartId} was found."));
    }

    [Test]
    public void CreateOrderFromCartAsync_ShouldThrowKeyNotFoundException_WhenShippingOptionNotFound()
    {
        const string cartId = "testCartId";
        const string shippingOptionId = "invalidShippingOptionId";
        var shoppingCart = new ShoppingCart
        {
            Id = cartId,
            UserId = "testUserId",
            Items = [new CartItem { ProductId = "product1", Quantity = 2 }]
        };
        var shippingOptions = new List<ShippingOption>
        {
            new() { Id = "testShippingOptionId", Name = "test", Price = 5, DeliveryDays = 3 }
        };

        _mockShoppingCartService.Setup(s => s.GetCartByCartIdAsync(cartId)).ReturnsAsync(shoppingCart);
        _mockShippingService.Setup(s => s.GetShippingOptions()).ReturnsAsync(shippingOptions);
        
        var ex = Assert.ThrowsAsync<KeyNotFoundException>(() => _orderService.CreateOrderFromCartAsync(cartId, shippingOptionId));
        Assert.That(ex.Message, Is.EqualTo($"No shipping option with ID {shippingOptionId} was found."));
    }
    
     [Test]
    public async Task GetOrderById_ShouldReturnOrder_WhenOrderExists()
    {
        const string orderId = "existingOrderId";
        var expectedOrder = new Order
        {
            Id = orderId,
            CustomerId = "testUserId",
            Items = new List<OrderProduct>(),
            ShippingOption = new ShippingOption { Id = "testShippingOptionId", Name = "test", Price = 5, DeliveryDays = 3 },
            Status = OrderStatus.Pending,
            OrderDate = DateTime.UtcNow,
            TotalPrice = 100m
        };
        
        var mockCursor = new Mock<IAsyncCursor<Order>>();
        mockCursor.SetupSequence(x => x.Current).Returns(new List<Order> { expectedOrder });
        mockCursor.Setup(x => x.MoveNext(It.IsAny<CancellationToken>())).Returns(true);
        mockCursor.Setup(x => x.MoveNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);
        
        _mockOrderCollection.Setup(c => c.FindAsync(It.IsAny<FilterDefinition<Order>>(), It.IsAny<FindOptions<Order, Order>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockCursor.Object);
        
        var order = await _orderService.GetOrderById(orderId);
        
        Assert.That(order, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(order.Id, Is.EqualTo(expectedOrder.Id));
            Assert.That(order.CustomerId, Is.EqualTo(expectedOrder.CustomerId));
            Assert.That(order.TotalPrice, Is.EqualTo(expectedOrder.TotalPrice));
        });
    }

    [Test]
    public void GetOrderById_ShouldThrowKeyNotFoundException_WhenOrderDoesNotExist()
    {
        const string orderId = "nonExistingOrderId";
        
        var mockCursor = new Mock<IAsyncCursor<Order>>();
        mockCursor.SetupSequence(x => x.Current).Returns(new List<Order>());
        mockCursor.Setup(x => x.MoveNext(It.IsAny<CancellationToken>())).Returns(false);
        mockCursor.Setup(x => x.MoveNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(false);
        
        _mockOrderCollection.Setup(c => c.FindAsync(It.IsAny<FilterDefinition<Order>>(), It.IsAny<FindOptions<Order, Order>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockCursor.Object);
        
        var ex = Assert.ThrowsAsync<KeyNotFoundException>(() => _orderService.GetOrderById(orderId));
        Assert.That(ex.Message, Is.EqualTo("Order not found with id: " + orderId));
    }
    
    [Test]
    public async Task ApplyShippingOption_ShouldUpdateOrderWithNewShippingOption()
    {
        const string orderId = "existingOrderId";
        const string shippingOptionId = "newShippingOptionId";
        var order = new Order
        {
            Id = orderId,
            CustomerId = "testUserId",
            Items = new List<OrderProduct>(),
            ShippingOption = new ShippingOption { Id = "testShippingOptionId", Name = "test", Price = 5, DeliveryDays = 3 },
            Status = OrderStatus.Pending,
            OrderDate = DateTime.UtcNow,
            TotalPrice = 100m
        };
        var shippingOptions = new List<ShippingOption>
        {
            new ShippingOption { Id = shippingOptionId, Name = "test", Price = 10, DeliveryDays = 3 }
        };

        var mockCursor = new Mock<IAsyncCursor<Order>>();
        mockCursor.SetupSequence(x => x.Current).Returns(new List<Order> { order });
        mockCursor.Setup(x => x.MoveNext(It.IsAny<CancellationToken>())).Returns(true);
        mockCursor.Setup(x => x.MoveNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        _mockOrderCollection.Setup(c => c.FindAsync(It.IsAny<FilterDefinition<Order>>(), It.IsAny<FindOptions<Order, Order>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockCursor.Object);

        _mockShippingService.Setup(s => s.GetShippingOptions()).ReturnsAsync(shippingOptions);

        _mockOrderCollection.Setup(c => c.UpdateOneAsync(It.IsAny<FilterDefinition<Order>>(), It.IsAny<UpdateDefinition<Order>>(), null, default))
            .ReturnsAsync(new UpdateResult.Acknowledged(1, 1, null));
        
        await _orderService.ApplyShippingOption(orderId, shippingOptionId);
        
        _mockOrderCollection.Verify(c => c.UpdateOneAsync(It.IsAny<FilterDefinition<Order>>(), It.IsAny<UpdateDefinition<Order>>(), null, default), Times.Once);
    }

    [Test]
    public void ApplyShippingOption_ShouldThrowKeyNotFoundException_WhenOrderNotFound()
    {
        const string orderId = "nonExistingOrderId";
        const string shippingOptionId = "newShippingOptionId";

        var mockCursor = new Mock<IAsyncCursor<Order>>();
        mockCursor.SetupSequence(x => x.Current).Returns(new List<Order>());
        mockCursor.Setup(x => x.MoveNext(It.IsAny<CancellationToken>())).Returns(false);
        mockCursor.Setup(x => x.MoveNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(false);

        _mockOrderCollection.Setup(c => c.FindAsync(It.IsAny<FilterDefinition<Order>>(), It.IsAny<FindOptions<Order, Order>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockCursor.Object);
        
        var ex = Assert.ThrowsAsync<KeyNotFoundException>(() => _orderService.ApplyShippingOption(orderId, shippingOptionId));
        Assert.That(ex.Message, Is.EqualTo($"No order with ID {orderId} was found."));
    }

    [Test]
    public void ApplyShippingOption_ShouldThrowKeyNotFoundException_WhenShippingOptionNotFound()
    {
        const string orderId = "existingOrderId";
        const string shippingOptionId = "invalidShippingOptionId";
        var order = new Order
        {
            Id = orderId,
            CustomerId = "testUserId",
            Items = new List<OrderProduct>(),
            ShippingOption = new ShippingOption { Id = "testShippingOptionId", Name = "test", Price = 5, DeliveryDays = 3 },
            Status = OrderStatus.Pending,
            OrderDate = DateTime.UtcNow,
            TotalPrice = 100m
        };
        var shippingOptions = new List<ShippingOption>();

        var mockCursor = new Mock<IAsyncCursor<Order>>();
        mockCursor.SetupSequence(x => x.Current).Returns(new List<Order> { order });
        mockCursor.Setup(x => x.MoveNext(It.IsAny<CancellationToken>())).Returns(true);
        mockCursor.Setup(x => x.MoveNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        _mockOrderCollection.Setup(c => c.FindAsync(It.IsAny<FilterDefinition<Order>>(), It.IsAny<FindOptions<Order, Order>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockCursor.Object);
        _mockShippingService.Setup(s => s.GetShippingOptions()).ReturnsAsync(shippingOptions);
        
        var ex = Assert.ThrowsAsync<KeyNotFoundException>(() => _orderService.ApplyShippingOption(orderId, shippingOptionId));
        Assert.That(ex.Message, Is.EqualTo($"No shipping option with ID {shippingOptionId} was found."));
    }

    [Test]
    public void ApplyShippingOption_ShouldThrowInvalidOperationException_WhenUpdateFails()
    {
        const string orderId = "existingOrderId";
        const string shippingOptionId = "newShippingOptionId";
        var order = new Order
        {
            Id = orderId,
            CustomerId = "testUserId",
            Items = new List<OrderProduct>(),
            ShippingOption = new ShippingOption { Id = "testShippingOptionId", Name = "test", Price = 5, DeliveryDays = 3 },
            Status = OrderStatus.Pending,
            OrderDate = DateTime.UtcNow,
            TotalPrice = 100m
        };
        var shippingOptions = new List<ShippingOption>
        {
            new ShippingOption { Id = shippingOptionId, Name = "test", Price = 10, DeliveryDays = 3 }
        };

        var mockCursor = new Mock<IAsyncCursor<Order>>();
        mockCursor.SetupSequence(x => x.Current).Returns(new List<Order> { order });
        mockCursor.Setup(x => x.MoveNext(It.IsAny<CancellationToken>())).Returns(true);
        mockCursor.Setup(x => x.MoveNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        _mockOrderCollection.Setup(c => c.FindAsync(It.IsAny<FilterDefinition<Order>>(), It.IsAny<FindOptions<Order, Order>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockCursor.Object);
        _mockShippingService.Setup(s => s.GetShippingOptions()).ReturnsAsync(shippingOptions);
        _mockOrderCollection.Setup(c => c.UpdateOneAsync(It.IsAny<FilterDefinition<Order>>(), It.IsAny<UpdateDefinition<Order>>(), null, default))
            .ReturnsAsync(new UpdateResult.Acknowledged(0, 0, null));
        
        var ex = Assert.ThrowsAsync<InvalidOperationException>(() => _orderService.ApplyShippingOption(orderId, shippingOptionId));
        Assert.That(ex.Message, Is.EqualTo($"Failed to apply shipping option to order with ID {orderId}."));
    }
    
    [Test]
    public async Task UpdateOrderStatus_ShouldUpdateOrderStatusSuccessfully()
    {
        const string orderId = "existingOrderId";
        const OrderStatus newStatus = OrderStatus.Shipped;

        _mockOrderCollection.Setup(c => c.UpdateOneAsync(It.IsAny<FilterDefinition<Order>>(), It.IsAny<UpdateDefinition<Order>>(), null, default))
            .ReturnsAsync(new UpdateResult.Acknowledged(1, 1, null));
        
        await _orderService.UpdateOrderStatus(orderId, newStatus);
        
        _mockOrderCollection.Verify(c => c.UpdateOneAsync(It.IsAny<FilterDefinition<Order>>(), It.IsAny<UpdateDefinition<Order>>(), null, default), Times.Once);
    }

    [Test]
    public void UpdateOrderStatus_ShouldThrowInvalidOperationException_WhenUpdateFails()
    {
        const string orderId = "existingOrderId";
        const OrderStatus newStatus = OrderStatus.Shipped;

        _mockOrderCollection.Setup(c => c.UpdateOneAsync(It.IsAny<FilterDefinition<Order>>(), It.IsAny<UpdateDefinition<Order>>(), null, default))
            .ReturnsAsync(new UpdateResult.Acknowledged(0, 0, null));
        
        var ex = Assert.ThrowsAsync<InvalidOperationException>(() => _orderService.UpdateOrderStatus(orderId, newStatus));
        Assert.That(ex.Message, Is.EqualTo($"Failed to update the status of order with ID {orderId}."));
    }
    
    [Test]
    public async Task GetOrderDetails_ShouldReturnOrderDetailDto_WhenOrderExists()
    {
        const string orderId = "existingOrderId";
        var order = new Order
        {
            Id = orderId,
            CustomerId = "testUserId",
            Items = new List<OrderProduct>
            {
                new() { Id = "product1", Name = "Product 1", Price = 10, Quantity = 2 },
                new() { Id = "product2", Name = "Product 2", Price = 20, Quantity = 1 }
            },
            ShippingOption = new ShippingOption { Id = "1", Name = "test", Price = 5, DeliveryDays = 3 },
            TotalPrice = 45
        };

        var mockCursor = new Mock<IAsyncCursor<Order>>();
        mockCursor.SetupSequence(x => x.Current).Returns(new List<Order> { order });
        mockCursor.Setup(x => x.MoveNext(It.IsAny<CancellationToken>())).Returns(true);
        mockCursor.Setup(x => x.MoveNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        _mockOrderCollection.Setup(c => c.FindAsync(It.IsAny<FilterDefinition<Order>>(), It.IsAny<FindOptions<Order, Order>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockCursor.Object);
        
        var orderDetail = await _orderService.GetOrderDetails(orderId);
        
        Assert.That(orderDetail, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(orderDetail.OrderId, Is.EqualTo(order.Id));
            Assert.That(orderDetail.UserId, Is.EqualTo(order.CustomerId));
            Assert.That(orderDetail.TotalPrice, Is.EqualTo(order.TotalPrice));
            Assert.That(orderDetail.ShippingCost, Is.EqualTo(order.ShippingOption.Price));
            Assert.That(orderDetail.Items!, Has.Count.EqualTo(2));
        });
        Assert.Multiple(() =>
        {
            Assert.That(orderDetail.Items?[0].Id, Is.EqualTo("product1"));
            Assert.That(orderDetail.Items?[0].TotalPrice, Is.EqualTo(20));
        });
    }

    [Test]
    public void GetOrderDetails_ShouldThrowKeyNotFoundException_WhenOrderNotFound()
    {
        const string orderId = "nonExistingOrderId";

        var mockCursor = new Mock<IAsyncCursor<Order>>();
        mockCursor.SetupSequence(x => x.Current).Returns(new List<Order>());
        mockCursor.Setup(x => x.MoveNext(It.IsAny<CancellationToken>())).Returns(false);
        mockCursor.Setup(x => x.MoveNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(false);

        _mockOrderCollection.Setup(c => c.FindAsync(It.IsAny<FilterDefinition<Order>>(), It.IsAny<FindOptions<Order, Order>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockCursor.Object);

        var ex = Assert.ThrowsAsync<KeyNotFoundException>(() => _orderService.GetOrderDetails(orderId));
        Assert.That(ex.Message, Is.EqualTo($"No order with ID {orderId} was found."));
    }
    
     [Test]
    public async Task EstimateDeliveryDate_ShouldReturnCorrectDate_WhenAllItemsAreInStock()
    {
        const string orderId = "existingOrderId";
        var order = new Order
        {
            Id = orderId,
            CustomerId = "testUserId",
            Items = new List<OrderProduct>
            {
                new() { Id = "product1", Name = "Product 1", Price = 10, Quantity = 2, Stock = 5 },
                new() { Id = "product2", Name = "Product 2", Price = 20, Quantity = 1, Stock = 5 }
            },
            ShippingOption = new ShippingOption { Price = 5, Name = "test", DeliveryDays = 3 },
            TotalPrice = 45
        };

        var mockCursor = new Mock<IAsyncCursor<Order>>();
        mockCursor.SetupSequence(x => x.Current).Returns(new List<Order> { order });
        mockCursor.Setup(x => x.MoveNext(It.IsAny<CancellationToken>())).Returns(true);
        mockCursor.Setup(x => x.MoveNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        _mockOrderCollection.Setup(c => c.FindAsync(It.IsAny<FilterDefinition<Order>>(), It.IsAny<FindOptions<Order, Order>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockCursor.Object);

        var expectedDeliveryDate = DateTime.UtcNow.AddDays(order.ShippingOption.DeliveryDays);
        var deliveryDate = await _orderService.EstimateDeliveryDate(orderId);
        
        Assert.That(deliveryDate.Date, Is.EqualTo(expectedDeliveryDate.Date));
    }

    [Test]
    public async Task EstimateDeliveryDate_ShouldReturnCorrectDate_WhenItemsAreOutOfStock()
    {
        const string orderId = "existingOrderId";
        var order = new Order
        {
            Id = orderId,
            CustomerId = "testUserId",
            Items = new List<OrderProduct>
            {
                new() { Id = "product1", Name = "Product 1", Price = 10, Quantity = 2, Stock = 1 }, // Out of stock
                new() { Id = "product2", Name = "Product 2", Price = 20, Quantity = 1, Stock = 5 }
            },
            ShippingOption = new ShippingOption { Price = 5, Name = "test", DeliveryDays = 3 },
            TotalPrice = 45
        };

        var mockCursor = new Mock<IAsyncCursor<Order>>();
        mockCursor.SetupSequence(x => x.Current).Returns(new List<Order> { order });
        mockCursor.Setup(x => x.MoveNext(It.IsAny<CancellationToken>())).Returns(true);
        mockCursor.Setup(x => x.MoveNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        _mockOrderCollection.Setup(c => c.FindAsync(It.IsAny<FilterDefinition<Order>>(), It.IsAny<FindOptions<Order, Order>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockCursor.Object);

        var expectedDeliveryDate = DateTime.UtcNow.AddDays(order.ShippingOption.DeliveryDays + 14);
        var deliveryDate = await _orderService.EstimateDeliveryDate(orderId);
        
        Assert.That(deliveryDate.Date, Is.EqualTo(expectedDeliveryDate.Date));
    }

    [Test]
    public void EstimateDeliveryDate_ShouldThrowKeyNotFoundException_WhenOrderNotFound()
    {
        const string orderId = "nonExistingOrderId";

        var mockCursor = new Mock<IAsyncCursor<Order>>();
        mockCursor.SetupSequence(x => x.Current).Returns(new List<Order>());
        mockCursor.Setup(x => x.MoveNext(It.IsAny<CancellationToken>())).Returns(false);
        mockCursor.Setup(x => x.MoveNextAsync(It.IsAny<CancellationToken>())).ReturnsAsync(false);

        _mockOrderCollection.Setup(c => c.FindAsync(It.IsAny<FilterDefinition<Order>>(), It.IsAny<FindOptions<Order, Order>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockCursor.Object);
        
        var ex = Assert.ThrowsAsync<KeyNotFoundException>(() => _orderService.EstimateDeliveryDate(orderId));
        Assert.That(ex.Message, Is.EqualTo($"No order with ID {orderId} was found."));
    }
}