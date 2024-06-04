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
    // TODO remaining tests for controller actions
}