using MongoDB.Driver;
using Moq;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Service;

namespace OrderProcessingTests;

[TestFixture]
public class ShoppingCartServiceTests
{
    private Mock<IMongoCollection<ShoppingCart>> _mockCollection;
    private Mock<IAsyncCursor<ShoppingCart>> _mockCursor;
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
        _mockCursor = new Mock<IAsyncCursor<ShoppingCart>>();
    }

    [Test]
    public async Task AddItemToCart_AddsItemSuccessfully()
    {
        const string cartId = "507f1f77bcf86cd799439011";
        var newItem = new CartItem { ProductId = "507f1f77bcf86cd799439012", Quantity = 1};

        _mockCollection.Setup(x => x.UpdateOneAsync(It.IsAny<FilterDefinition<ShoppingCart>>(), 
                It.IsAny<UpdateDefinition<ShoppingCart>>(),
                It.IsAny<UpdateOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UpdateResult.Acknowledged(1, 1, null));
        
        await _service.AddItemToCart(cartId, newItem.ProductId, newItem.Quantity);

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
        var newItem = new CartItem { ProductId = "507f1f77bcf86cd799439012", Quantity = 1};

        _mockCollection.Setup(x => x.UpdateOneAsync(It.IsAny<FilterDefinition<ShoppingCart>>(), 
                It.IsAny<UpdateDefinition<ShoppingCart>>(),
                It.IsAny<UpdateOptions>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UpdateResult.Acknowledged(0, 0, null));
        
        var ex = Assert.ThrowsAsync<InvalidOperationException>(() => _service.AddItemToCart(cartId, newItem.ProductId, newItem.Quantity));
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
    
    [Test]
    public async Task UpdateItemQuantity_WhenSuccessful_ShouldUpdateQuantity()
    {
        const string cartId = "cart123";
        const string itemId = "item123";
        const int newQuantity = 2;
        var updateResult = new UpdateResult.Acknowledged(1, 1, null);

        _mockCollection.Setup(x => x.UpdateOneAsync(It.IsAny<FilterDefinition<ShoppingCart>>(), 
                It.IsAny<UpdateDefinition<ShoppingCart>>(), 
                null, CancellationToken.None))
            .ReturnsAsync(updateResult);
        
        await _service.UpdateItemQuantity(cartId, itemId, newQuantity);
        
        _mockCollection.Verify(x => x.UpdateOneAsync(It.IsAny<FilterDefinition<ShoppingCart>>(), 
            It.IsAny<UpdateDefinition<ShoppingCart>>(), 
            null, CancellationToken.None), Times.Once);
    }
    
    [Test]
    public void UpdateItemQuantity_WhenItemNotFound_ShouldThrowInvalidOperationException()
    {
        const string cartId = "cart123";
        const string itemId = "itemNotFound";
        const int newQuantity = 2;
        var updateResult = new UpdateResult.Acknowledged(1, 0, null);

        _mockCollection.Setup(x => x.UpdateOneAsync(It.IsAny<FilterDefinition<ShoppingCart>>(), 
                It.IsAny<UpdateDefinition<ShoppingCart>>(), 
                null, CancellationToken.None))
            .ReturnsAsync(updateResult);
        
        Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateItemQuantity(cartId, itemId, newQuantity));
    }
    
    [Test]
    public void UpdateItemQuantity_WhenQuantityIsLessThanZero_ShouldThrowArgumentException()
    {
        const string cartId = "cart123";
        const string itemId = "item123";
        const int newQuantity = -1;

        // Act & Assert
        var ex = Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateItemQuantity(cartId, itemId, newQuantity));
        Assert.That(ex.Message, Does.Contain("Quantity cannot be less than 0"));
    }
    
    [Test]
    public async Task UpdateItemQuantity_WhenQuantityIsZero_ShouldRemoveItemFromCart()
    {
        const string cartId = "cart123";
        const string itemId = "item123";
        const int newQuantity = 0;
        var updateResult = new UpdateResult.Acknowledged(1, 1, null);

        _mockCollection.Setup(x => x.UpdateOneAsync(It.IsAny<FilterDefinition<ShoppingCart>>(), 
                It.IsAny<UpdateDefinition<ShoppingCart>>(), 
                null, CancellationToken.None))
            .ReturnsAsync(updateResult);
        
        await _service.UpdateItemQuantity(cartId, itemId, newQuantity);
        
        _mockCollection.Verify(x => x.UpdateOneAsync(It.IsAny<FilterDefinition<ShoppingCart>>(), 
            It.IsAny<UpdateDefinition<ShoppingCart>>(), 
            null, CancellationToken.None), Times.Once);
    }
    
    [Test]
    public async Task ClearCart_WhenSuccessful_ShouldClearCart()
    {
        const string cartId = "cart123";
        var updateResult = new UpdateResult.Acknowledged(1, 1, null);

        _mockCollection.Setup(x => x.UpdateOneAsync(It.IsAny<FilterDefinition<ShoppingCart>>(), 
                It.IsAny<UpdateDefinition<ShoppingCart>>(), 
                null, CancellationToken.None))
            .ReturnsAsync(updateResult);

        // Act
        await _service.ClearCart(cartId);

        // Assert
        _mockCollection.Verify(x => x.UpdateOneAsync(
            It.IsAny<FilterDefinition<ShoppingCart>>(),
            It.IsAny<UpdateDefinition<ShoppingCart>>(),
            null,
            CancellationToken.None
        ), Times.Once());
    }
    
    [Test]
    public void ClearCart_WhenCartNotFound_ShouldThrowInvalidOperationException()
    {
        // Arrange
        const string cartId = "nonexistentCart";
        var updateResult = new UpdateResult.Acknowledged(0, 0, null);

        _mockCollection.Setup(x => x.UpdateOneAsync(
            It.IsAny<FilterDefinition<ShoppingCart>>(),
            It.IsAny<UpdateDefinition<ShoppingCart>>(),
            null,
            CancellationToken.None
        )).ReturnsAsync(updateResult);
        
        Assert.ThrowsAsync<InvalidOperationException>(() => _service.ClearCart(cartId));
    }
    
    [Test]
    public async Task GetShoppingCartTotalPrice_ReturnsCorrectTotalPrice()
    {
        const string cartId = "1";
        var productPrices = new Dictionary<string, decimal>
        {
            { "p1", 10m },
            { "p2", 20m }
        };

        _mockCollection.Setup(c => c.FindAsync(It.IsAny<FilterDefinition<ShoppingCart>>(),
            It.IsAny<FindOptions<ShoppingCart, ShoppingCart>>(),
            It.IsAny<CancellationToken>())).ReturnsAsync(_mockCursor.Object);
        _mockCursor.Setup(c => c.Current).Returns(new List<ShoppingCart> { new ShoppingCart {UserId = "2", Id = "1", Items = new List<CartItem> { new CartItem { ProductId = "p1", Quantity = 2 }, new CartItem { ProductId = "p2", Quantity = 1 } } } });
        _mockCursor.SetupSequence(c => c.MoveNext(It.IsAny<CancellationToken>())).Returns(true).Returns(false);
        _mockCursor.SetupSequence(c => c.MoveNextAsync(It.IsAny<CancellationToken>())).Returns(Task.FromResult(true)).Returns(Task.FromResult(false));
        
        var totalPrice = await _service.GetShoppingCartTotalPrice(cartId, productPrices);
        
        Assert.That(totalPrice, Is.EqualTo(40m));
    }
    
    [Test]
    public void GetShoppingCartTotalPrice_ThrowsKeyNotFoundException_WhenCartNotFound()
    {
        // Arrange
        const string cartId = "nonexistent";
        var productPrices = new Dictionary<string, decimal>();

        _mockCursor.Setup(c => c.Current).Returns(new List<ShoppingCart>());
        _mockCollection.Setup(c => c.FindAsync(It.IsAny<FilterDefinition<ShoppingCart>>(),
            It.IsAny<FindOptions<ShoppingCart, ShoppingCart>>(),
            It.IsAny<CancellationToken>())).ReturnsAsync(_mockCursor.Object);

        // Act & Assert
        var exception = Assert.ThrowsAsync<KeyNotFoundException>(() => _service.GetShoppingCartTotalPrice(cartId, productPrices));
        Assert.That(exception.Message, Is.EqualTo("No shopping cart with ID nonexistent was found."));
    }

}