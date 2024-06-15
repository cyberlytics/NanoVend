using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using Moq;
using OrderProcessingAPI.Controllers;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Service;

namespace OrderProcessingTests;

[TestFixture]
public class ShoppingCartControllerTests
{
    private Mock<ILogger<ShoppingCartService>> _mockLogger;
    private Mock<IShoppingCartService> _mockShoppingCartService;
    private ShoppingCartController _controller;

    [SetUp]
    public void SetUp()
    {
        var mockMongoClient = new Mock<IMongoClient>();
        var mockDatabase = new Mock<IMongoDatabase>();
        mockMongoClient.Setup(c => c.GetDatabase(It.IsAny<string>(), 
            It.IsAny<MongoDatabaseSettings>())).Returns(mockDatabase.Object);
        var mockCollection = new Mock<IMongoCollection<ShoppingCart>>();
        mockDatabase.Setup(d => d.GetCollection<ShoppingCart>(It.IsAny<string>(), 
            It.IsAny<MongoCollectionSettings>())).Returns(mockCollection.Object);
        _mockLogger = new Mock<ILogger<ShoppingCartService>>();
        _mockShoppingCartService = new Mock<IShoppingCartService>();
        _controller = new ShoppingCartController(_mockLogger.Object, _mockShoppingCartService.Object);
    }

    [Test]
    public async Task CreateCart_ReturnsCreatedResponse()
    {
        const string userId = "testUser";
        var expectedCart = new ShoppingCart { UserId = userId, Id = "123" };
        _mockShoppingCartService.Setup(s => s.CreateCartAsync(It.IsAny<string>()))
            .ReturnsAsync(expectedCart);
        
        var result = await _controller.CreateCart(userId);
        
        Assert.That(result, Is.InstanceOf<CreatedAtActionResult>()); // Check type of result
        var createdResult = result as CreatedAtActionResult; // Casting, to access value
        Assert.That(createdResult, Is.Not.Null);
        var returnValue = createdResult.Value as ShoppingCart;
        Assert.That(returnValue, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(returnValue.UserId, Is.EqualTo(userId));
            Assert.That(returnValue.Id, Is.EqualTo("123"));
        });
    }
    
    [Test]
    public async Task CreateCart_WhenServiceThrowsException_ReturnsBadRequest()
    {
        const string userId = "testUser";
        const string expectedExceptionMessage = "An error occurred";
        _mockShoppingCartService.Setup(s => s.CreateCartAsync(It.IsAny<string>()))
            .ThrowsAsync(new Exception(expectedExceptionMessage));
        
        var result = await _controller.CreateCart(userId);
        
        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult, Is.Not.Null, "The result should be a BadRequestObjectResult.");
        Assert.That(badRequestResult.Value, Is.EqualTo(expectedExceptionMessage));
    }

    [Test]
    public async Task GetCartByCartId_ReturnsOkObjectResult()
    {
        const string cartId = "123";
        var expectedCart = new ShoppingCart { Id = cartId };
        _mockShoppingCartService.Setup(s => s.GetCartByCartIdAsync(cartId))
            .ReturnsAsync(expectedCart);
        
        var result = await _controller.GetCartByCartId(cartId);
        
        Assert.That(result, Is.InstanceOf<OkObjectResult>()); // Check type of result
        var okResult = result as OkObjectResult; // Casting, to access value
        Assert.That(okResult, Is.Not.Null);
        var cart = okResult.Value as ShoppingCart;
        Assert.That(cart, Is.Not.Null);
        Assert.That(cart.Id, Is.EqualTo(cartId));
    }
    
    [Test]
    public async Task GetCartByUserId_ReturnsOkObjectResult()
    {
        // TODO fix this test
        // const string userId = "123";
        // var expectedCart = new ShoppingCart { UserId = userId };
        // _mockShoppingCartService.Setup(s => s.GetCartByUserIdAsync(userId))
        //     .ReturnsAsync(expectedCart);
        //
        // var result = await _controller.GetCartByUserId(userId);
        //
        // Assert.That(result, Is.InstanceOf<OkObjectResult>()); // Check type of result
        // var okResult = result as OkObjectResult; // Casting, to access value
        // Assert.That(okResult, Is.Not.Null);
        // var cart = okResult.Value as ShoppingCart;
        // Assert.That(cart, Is.Not.Null);
        // Assert.That(cart.UserId, Is.EqualTo(userId));
    }
    
    [Test]
    public async Task AddItemToCart_ReturnsOk()
    {
        const string cartId = "123";
        var item = new CartItem { ProductId = "001", Quantity = 1 };

        _mockShoppingCartService.Setup(s => s.AddItemToCart(cartId, item))
            .Returns(Task.CompletedTask);

        var result = await _controller.AddItemToCart(cartId, item);

        Assert.That(result, Is.InstanceOf<OkResult>());
    }
    
    [Test]
    public async Task AddItemToCart_ReturnsBadRequestWithMessage()
    {
        const string cartId = "123";
        var item = new CartItem { ProductId = "002", Quantity = 2 };
        const string exceptionMessage = "An error occurred";

        _mockShoppingCartService.Setup(s => s.AddItemToCart(cartId, item))
            .ThrowsAsync(new Exception(exceptionMessage));
        
        var result = await _controller.AddItemToCart(cartId, item);
        
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult, Is.Not.Null);
        Assert.That(badRequestResult.Value, Is.EqualTo(exceptionMessage));
    }
    
    [Test]
    public async Task RemoveItemFromCart_ReturnsOk()
    {
        const string cartId = "cart123";
        const string itemId = "item123";

        _mockShoppingCartService.Setup(s => s.RemoveItemFromCart(cartId, itemId))
            .Returns(Task.CompletedTask);
        
        var result = await _controller.RemoveItemFromCart(cartId, itemId);
        
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo($"Item {itemId} removed from cart {cartId}"));
    }
    
    [Test]
    public async Task RemoveItemFromCart_ReturnsBadRequest()
    {
        const string cartId = "cart123";
        const string itemId = "item999";
        const string exceptionMessage = "Item not found";

        _mockShoppingCartService.Setup(s => s.RemoveItemFromCart(cartId, itemId))
            .ThrowsAsync(new InvalidOperationException(exceptionMessage));
        
        var result = await _controller.RemoveItemFromCart(cartId, itemId);
        
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult?.Value, Is.EqualTo(exceptionMessage));
    }

    [Test]
    public async Task RemoveItemFromCart_ReturnsInternalServerError()
    {
        const string cartId = "cart123";
        const string itemId = "item123";
        const string unexpectedErrorMessage = "An unexpected error occurred";
    
        _mockShoppingCartService.Setup(s => s.RemoveItemFromCart(cartId, itemId))
                   .ThrowsAsync(new Exception("Internal Server Error"));
        
        var result = await _controller.RemoveItemFromCart(cartId, itemId);
        
        Assert.That(result, Is.InstanceOf<ObjectResult>());
        var objectResult = result as ObjectResult;
        Assert.Multiple(() =>
        {
            Assert.That(objectResult?.StatusCode, Is.EqualTo(500));
            Assert.That(objectResult?.Value, Is.EqualTo(unexpectedErrorMessage));
        });
    }
    
    [Test]
    public async Task UpdateItemQuantity_WhenSuccessful_ReturnsOk()
    {
        const string cartId = "cart123";
        const string itemId = "item123";
        const int newQuantity = 2;

        _mockShoppingCartService.Setup(s => s.UpdateItemQuantity(cartId, itemId, newQuantity))
            .Returns(Task.CompletedTask);
        
        var result = await _controller.UpdateItemQuantity(cartId, itemId, newQuantity);
        
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo($"Updated quantity of item {itemId} in cart {cartId} to {newQuantity}"));
    }
    
    [Test]
    public async Task UpdateItemQuantity_WhenItemNotFound_ReturnsNotFound()
    {
        const string cartId = "cart123";
        const string itemId = "itemNotFound";
        const int newQuantity = 2;

        _mockShoppingCartService.Setup(s => s.UpdateItemQuantity(cartId, itemId, newQuantity))
            .Throws(new InvalidOperationException("Item not found"));

        var result = await _controller.UpdateItemQuantity(cartId, itemId, newQuantity);
        
        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        var notFoundResult = result as NotFoundObjectResult;
        Assert.That(notFoundResult?.Value, Is.EqualTo("Item not found"));
    }
    
    [Test]
    public async Task UpdateItemQuantity_WhenQuantityIsLessThanZero_ReturnsBadRequest()
    {
        const string cartId = "cart123";
        const string itemId = "item123";
        const int newQuantity = -1;

        _mockShoppingCartService.Setup(s => s.UpdateItemQuantity(cartId, itemId, newQuantity))
            .Throws(new ArgumentException("Quantity cannot be less than 0"));
        
        var result = await _controller.UpdateItemQuantity(cartId, itemId, newQuantity);
        
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult?.Value, Is.EqualTo("Quantity cannot be less than 0"));
    }
    
    [Test]
    public async Task UpdateItemQuantity_ReturnsInternalServerError()
    {
        const string cartId = "cart123";
        const string itemId = "item123";
        const int newQuantity = 0;

        const string errMsg = "An unexpected error occurred while updating item quantity.";

        _mockShoppingCartService.Setup(s => s.UpdateItemQuantity(cartId, itemId, newQuantity))
            .Throws(new Exception(errMsg));
        
        var result = await _controller.UpdateItemQuantity(cartId, itemId, newQuantity);
        
        Assert.That(result, Is.InstanceOf<ObjectResult>());
        var objectResult = result as ObjectResult;
        Assert.Multiple(() =>
        {
            Assert.That(objectResult?.StatusCode, Is.EqualTo(500));
            Assert.That(objectResult?.Value, Is.EqualTo(errMsg));
        });
    }
    
    [Test]
    public async Task ClearCart_WhenSuccessful_ReturnsOk()
    {
        const string cartId = "cart123";

        _mockShoppingCartService.Setup(s => s.ClearCart(cartId)).Returns(Task.CompletedTask);
        
        var result = await _controller.ClearCart(cartId);

        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo($"The cart {cartId} has been cleared."));
    }
    
    [Test]
    public async Task ClearCart_WhenCartNotFound_ReturnsNotFound()
    {
        // Arrange
        const string cartId = "nonexistentCart";

        _mockShoppingCartService.Setup(s => s.ClearCart(cartId))
            .Throws(new InvalidOperationException("No shopping cart with ID was found to clear."));

        // Act
        var result = await _controller.ClearCart(cartId);

        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        var notFoundResult = result as NotFoundObjectResult;
        Assert.That(notFoundResult?.Value, Is.EqualTo("No shopping cart with ID was found to clear."));
    }

    [Test]
    public async Task ClearCart_ReturnsInternalServerError()
    {
        const string cartId = "cart123";

        const string errMsg = "An unexpected error occurred while clearing the cart.";

        _mockShoppingCartService.Setup(s => s.ClearCart(cartId))
            .Throws(new Exception(errMsg));
        
        var result = await _controller.ClearCart(cartId);
        
        Assert.That(result, Is.InstanceOf<ObjectResult>());
        var objectResult = result as ObjectResult;
        Assert.Multiple(() =>
        {
            Assert.That(objectResult?.StatusCode, Is.EqualTo(500));
            Assert.That(objectResult?.Value, Is.EqualTo(errMsg));
        });
    }
}