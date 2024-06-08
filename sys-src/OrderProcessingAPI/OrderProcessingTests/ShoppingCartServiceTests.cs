using MongoDB.Driver;
using Moq;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Service;

namespace OrderProcessingTests;

public class ShoppingCartServiceTests
{
    private Mock<IMongoCollection<ShoppingCart>> _mockCollection;
    private ShoppingCartService _service;

    [SetUp]
    public void Setup()
    {
        var mockClient = new Mock<IMongoClient>();
        var mockDatabase = new Mock<IMongoDatabase>();
        _mockCollection = new Mock<IMongoCollection<ShoppingCart>>();

        mockClient.Setup(c => c.GetDatabase(It.IsAny<string>(), null))
            .Returns(mockDatabase.Object);
        mockDatabase.Setup(d => d.GetCollection<ShoppingCart>(It.IsAny<string>(), null))
            .Returns(_mockCollection.Object);

        _service = new ShoppingCartService(mockClient.Object, "testDb", "ShoppingCarts");
    }

    [Test]
    public async Task AddItemToCart_AddsItemSuccessfully()
    {
        const string cartId = "507f1f77bcf86cd799439011";
        var newItem = new CartItem { ProductId = "507f1f77bcf86cd799439012", Quantity = 1, Price = 10.00m };

        _mockCollection.Setup(x => x.UpdateOneAsync(It.IsAny<FilterDefinition<ShoppingCart>>(), 
                It.IsAny<UpdateDefinition<ShoppingCart>>(),
                It.IsAny<UpdateOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UpdateResult.Acknowledged(1, 1, null));
        
        await _service.AddItemToCart(cartId, newItem);

        _mockCollection.Verify(x => x.UpdateOneAsync(
            It.IsAny<FilterDefinition<ShoppingCart>>(),
            It.IsAny<UpdateDefinition<ShoppingCart>>(),
            It.IsAny<UpdateOptions>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }
    
    [Test]
    public Task AddItemToCart_ThrowsInvalidOperation()
    {
        const string cartId = "507f1f77bcf86cd799439011";
        var newItem = new CartItem { ProductId = "507f1f77bcf86cd799439012", Quantity = 1, Price = 10.00m };

        _mockCollection.Setup(x => x.UpdateOneAsync(It.IsAny<FilterDefinition<ShoppingCart>>(), 
                It.IsAny<UpdateDefinition<ShoppingCart>>(),
                It.IsAny<UpdateOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UpdateResult.Acknowledged(0, 0, null));
        
        var ex = Assert.ThrowsAsync<InvalidOperationException>(() => _service.AddItemToCart(cartId, newItem));
        Assert.That(ex.Message, Is.EqualTo($"No shopping cart with ID {cartId} was found."));
        return Task.CompletedTask;
    }
    
    [Test]
    public async Task RemoveItemFromCart_WhenItemExists_RemovesItemSuccessfully()
    {
        const string cartId = "cart123";
        const string itemId = "item123";

        _mockCollection.Setup(x => x.UpdateOneAsync(It.IsAny<FilterDefinition<ShoppingCart>>(), 
                It.IsAny<UpdateDefinition<ShoppingCart>>(),
                It.IsAny<UpdateOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UpdateResult.Acknowledged(1, 1, null));
        
        await _service.RemoveItemFromCart(cartId, itemId);
        
        _mockCollection.Verify(x => x.UpdateOneAsync(It.IsAny<FilterDefinition<ShoppingCart>>(), 
            It.IsAny<UpdateDefinition<ShoppingCart>>(), 
            It.IsAny<UpdateOptions>(), 
            It.IsAny<CancellationToken>()), Times.Once);
    }
    
    [Test]
    public Task RemoveItemFromCart_WhenItemDoesNotExist_ThrowsInvalidOperationException()
    {
        const string cartId = "cart123";
        const string itemId = "item999";

        _mockCollection.Setup(x => x.UpdateOneAsync(It.IsAny<FilterDefinition<ShoppingCart>>(), 
                It.IsAny<UpdateDefinition<ShoppingCart>>(),
                It.IsAny<UpdateOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UpdateResult.Acknowledged(0, 0, null));
        
        var ex = Assert.ThrowsAsync<InvalidOperationException>(() => _service.RemoveItemFromCart(cartId, itemId));
        
        Assert.That(ex.Message, Is.EqualTo($"No item with ID {itemId} was found in cart {cartId}."));
        return Task.CompletedTask;
    }
    
    [Test]
    public async Task CreateCartAsync_CreatesCartSuccessfully()
    {
        const string userId = "testUser";
        _mockCollection.Setup(x => x.InsertOneAsync(It.IsAny<ShoppingCart>(), null, default))
            .Verifiable();

        var result = await _service.CreateCartAsync(userId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.UserId, Is.EqualTo(userId));
        _mockCollection.Verify(); // Verifies InsertOneAsync was called
    }
}