using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using Moq;
using OrderProcessingAPI.Api.Catalogue;
using OrderProcessingAPI.Api.Catalogue.Models;
using OrderProcessingAPI.Api.CRM;
using OrderProcessingAPI.Controllers;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Service;

namespace OrderProcessingTests;

[TestFixture]
public class ShoppingCartControllerTests
{
    private Mock<ILogger<ShoppingCartController>> _mockLogger;
    private Mock<IShoppingCartService> _mockShoppingCartService;
    private Mock<ICrmApiClient> _mockCrmApiClient;
    private Mock<ICatalogueApiClient> _mockCatalogueApiClient;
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
        _mockLogger = new Mock<ILogger<ShoppingCartController>>();
        _mockShoppingCartService = new Mock<IShoppingCartService>();
        _mockCrmApiClient = new Mock<ICrmApiClient>();
        _mockCatalogueApiClient = new Mock<ICatalogueApiClient>();
        _controller = new ShoppingCartController(_mockLogger.Object, _mockShoppingCartService.Object, _mockCrmApiClient.Object, _mockCatalogueApiClient.Object);
    }
    
    private void SetupMocks(Guid sessionId, string userId, ShoppingCart? expectedCart)
    {
        _mockCrmApiClient.Setup(client => client.GetUserId(sessionId.ToString()))
            .ReturnsAsync(userId);
        
        if (expectedCart != null)
        {
            _mockShoppingCartService.Setup(s => s.GetCartByUserIdAsync(userId))
                .ReturnsAsync(expectedCart);
        }

    }

    [Test]
    public async Task CreateCart_ReturnsCreatedResponse()
    {
        var sessionId = Guid.NewGuid();
        const string userId = "testUser";
        var expectedCart = new ShoppingCart { UserId = userId, Id = "123" };
        SetupMocks(sessionId, userId, expectedCart);
        _mockShoppingCartService.Setup(s => s.CreateCartAsync(It.IsAny<string>()))
            .ReturnsAsync(expectedCart);
        
        var result = await _controller.CreateCart(sessionId);
        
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
        var sessionId = Guid.NewGuid();
        const string userId = "testUser";
        const string expectedExceptionMessage = "An error occurred";
        SetupMocks(sessionId, userId, null);
        _mockShoppingCartService.Setup(s => s.CreateCartAsync(It.IsAny<string>()))
            .ThrowsAsync(new Exception(expectedExceptionMessage));
        
        var result = await _controller.CreateCart(sessionId);
        
        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult, Is.Not.Null, "The result should be a BadRequestObjectResult.");
        Assert.That(badRequestResult.Value, Is.EqualTo(expectedExceptionMessage));
    }

    [Test]
    public async Task GetCartByCartId_ReturnsOkObjectResult()
    {
        var sessionId = Guid.NewGuid();
        const string cartId = "123";
        const string userId = "testUser";
        var expectedCart = new ShoppingCart { Id = cartId, UserId = userId};
        
        SetupMocks(sessionId, userId, expectedCart);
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
        var sessionId = Guid.NewGuid();
        const string userId = "123";
        var expectedCart = new ShoppingCart { UserId = userId };
        SetupMocks(sessionId, userId, expectedCart);
        
        var result = await _controller.GetCartByUserId(sessionId);
        
        Assert.That(result, Is.InstanceOf<OkObjectResult>()); // Check type of result
        var okResult = result as OkObjectResult; // Casting, to access value
        Assert.That(okResult, Is.Not.Null);
        var cart = okResult.Value as ShoppingCart;
        Assert.That(cart, Is.Not.Null);
        Assert.That(cart.UserId, Is.EqualTo(userId));
    }
    
    [Test]
    public async Task AddItemToCart_ReturnsOk()
    {
        var sessionId = Guid.NewGuid();
        const string userId = "123";
        const string cartId = "123";
        var expectedCart = new ShoppingCart { Id = cartId, UserId = userId };
        var item = new CartItem { ProductId = "001", Quantity = 1 };
        
        SetupMocks(sessionId, userId, expectedCart);
        _mockShoppingCartService.Setup(s => s.AddItemToCart(cartId, item.ProductId, item.Quantity))
            .Returns(Task.CompletedTask);

        var result = await _controller.AddItemToCart(sessionId, item.ProductId, item.Quantity);

        Assert.That(result, Is.InstanceOf<OkResult>());
    }
    
    [Test]
    public async Task AddItemToCart_ReturnsBadRequestWithMessage()
    {
        var sessionId = Guid.NewGuid();
        const string userId = "123";
        const string cartId = "123";
        var expectedCart = new ShoppingCart { Id = cartId, UserId = userId };
        var item = new CartItem { ProductId = "002", Quantity = 2 };
        const string exceptionMessage = "An error occurred";

        SetupMocks(sessionId, userId, expectedCart);
        _mockShoppingCartService.Setup(s => s.AddItemToCart(cartId, item.ProductId, item.Quantity))
            .ThrowsAsync(new Exception(exceptionMessage));
        
        var result = await _controller.AddItemToCart(sessionId,item.ProductId, item.Quantity);
        
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult, Is.Not.Null);
        Assert.That(badRequestResult.Value, Is.EqualTo(exceptionMessage));
    }
    
    [Test]
    public async Task RemoveItemFromCart_ReturnsOk()
    {
        var sessionId = Guid.NewGuid();
        const string userId = "123";
        const string cartId = "cart123";
        const string itemId = "item123";
        var expectedCart = new ShoppingCart { Id = cartId, UserId = userId };

        SetupMocks(sessionId, userId, expectedCart);
        _mockShoppingCartService.Setup(s => s.RemoveItemFromCart(cartId, itemId))
            .Returns(Task.CompletedTask);
        
        var result = await _controller.RemoveItemFromCart(sessionId, itemId);
        
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo($"Item {itemId} removed from cart {cartId}"));
    }
    
    [Test]
    public async Task RemoveItemFromCart_ReturnsBadRequest()
    {
        var sessionId = Guid.NewGuid();
        const string userId = "123";
        const string cartId = "cart123";
        const string itemId = "item999";
        const string exceptionMessage = "Item not found";
        var expectedCart = new ShoppingCart { Id = cartId, UserId = userId };

        SetupMocks(sessionId, userId, expectedCart);
        _mockShoppingCartService.Setup(s => s.RemoveItemFromCart(cartId, itemId))
            .ThrowsAsync(new InvalidOperationException(exceptionMessage));
        
        var result = await _controller.RemoveItemFromCart(sessionId, itemId);
        
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult?.Value, Is.EqualTo(exceptionMessage));
    }

    [Test]
    public async Task RemoveItemFromCart_ReturnsInternalServerError()
    {
        var sessionId = Guid.NewGuid();
        const string userId = "123";
        const string cartId = "cart123";
        const string itemId = "item123";
        const string unexpectedErrorMessage = "An unexpected error occurred";
        var expectedCart = new ShoppingCart { Id = cartId, UserId = userId };
    
        SetupMocks(sessionId, userId, expectedCart);
        _mockShoppingCartService.Setup(s => s.RemoveItemFromCart(cartId, itemId))
                   .ThrowsAsync(new Exception("Internal Server Error"));
        
        var result = await _controller.RemoveItemFromCart(sessionId, itemId);
        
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
        var sessionId = Guid.NewGuid();
        const string userId = "123";
        const string cartId = "cart123";
        const string itemId = "item123";
        var expectedCart = new ShoppingCart { Id = cartId, UserId = userId };
        const int newQuantity = 2;

        SetupMocks(sessionId, userId, expectedCart);
        _mockShoppingCartService.Setup(s => s.UpdateItemQuantity(cartId, itemId, newQuantity))
            .Returns(Task.CompletedTask);
        
        var result = await _controller.UpdateItemQuantity(sessionId, itemId, newQuantity);
        
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo($"Updated quantity of item {itemId} in cart {cartId} to {newQuantity}"));
    }
    
    [Test]
    public async Task UpdateItemQuantity_WhenItemNotFound_ReturnsNotFound()
    {
        var sessionId = Guid.NewGuid();
        const string userId = "123";
        const string cartId = "cart123";
        const string itemId = "itemNotFound";
        var expectedCart = new ShoppingCart { Id = cartId, UserId = userId };
        const int newQuantity = 2;

        SetupMocks(sessionId, userId, expectedCart);
        _mockShoppingCartService.Setup(s => s.UpdateItemQuantity(cartId, itemId, newQuantity))
            .Throws(new InvalidOperationException("Item not found"));
        
        var result = await _controller.UpdateItemQuantity(sessionId, itemId, newQuantity);
        
        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        var notFoundResult = result as NotFoundObjectResult;
        Assert.That(notFoundResult?.Value, Is.EqualTo("Item not found"));
    }
    
    [Test]
    public async Task UpdateItemQuantity_WhenQuantityIsLessThanZero_ReturnsBadRequest()
    {
        var sessionId = Guid.NewGuid();
        const string userId = "123";
        const string cartId = "cart123";
        const string itemId = "item123";
        var expectedCart = new ShoppingCart { Id = cartId, UserId = userId };
        const int newQuantity = -1;

        SetupMocks(sessionId, userId, expectedCart);
        _mockShoppingCartService.Setup(s => s.UpdateItemQuantity(cartId, itemId, newQuantity))
            .Throws(new ArgumentException("Quantity cannot be less than 0"));
        
        var result = await _controller.UpdateItemQuantity(sessionId, itemId, newQuantity);
        
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult?.Value, Is.EqualTo("Quantity cannot be less than 0"));
    }
    
    [Test]
    public async Task UpdateItemQuantity_ReturnsInternalServerError()
    {
        var sessionId = Guid.NewGuid();
        const string userId = "123";
        const string cartId = "cart123";
        const string itemId = "item123";
        var expectedCart = new ShoppingCart { Id = cartId, UserId = userId };
        const int newQuantity = 0;

        const string errMsg = "An unexpected error occurred while updating item quantity.";

        SetupMocks(sessionId, userId, expectedCart);
        _mockShoppingCartService.Setup(s => s.UpdateItemQuantity(cartId, itemId, newQuantity))
            .Throws(new Exception(errMsg));
        
        var result = await _controller.UpdateItemQuantity(sessionId, itemId, newQuantity);
        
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
        var sessionId = Guid.NewGuid();
        const string userId = "123";
        const string cartId = "cart123";
        var expectedCart = new ShoppingCart { Id = cartId, UserId = userId };

        SetupMocks(sessionId, userId, expectedCart);
        _mockShoppingCartService.Setup(s => s.ClearCart(cartId)).Returns(Task.CompletedTask);
        
        var result = await _controller.ClearCart(sessionId);

        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo($"The cart {cartId} has been cleared."));
    }
    
    [Test]
    public async Task ClearCart_WhenCartNotFound_ReturnsNotFound()
    {
        var sessionId = Guid.NewGuid();
        const string userId = "123";
        const string cartId = "nonexistentCart";
        var expectedCart = new ShoppingCart { Id = cartId, UserId = userId };

        SetupMocks(sessionId, userId, expectedCart);
        _mockShoppingCartService.Setup(s => s.ClearCart(cartId))
            .Throws(new InvalidOperationException("No shopping cart with ID was found to clear."));
        
        var result = await _controller.ClearCart(sessionId);
        
        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        var notFoundResult = result as NotFoundObjectResult;
        Assert.That(notFoundResult?.Value, Is.EqualTo("No shopping cart with ID was found to clear."));
    }

    [Test]
    public async Task ClearCart_ReturnsInternalServerError()
    {
        var sessionId = Guid.NewGuid();
        const string userId = "123";
        const string cartId = "cart123";
        var expectedCart = new ShoppingCart { Id = cartId, UserId = userId };
        const string errMsg = "An unexpected error occurred while clearing the cart.";

        SetupMocks(sessionId, userId, expectedCart);
        _mockShoppingCartService.Setup(s => s.ClearCart(cartId))
            .Throws(new Exception(errMsg));
        
        var result = await _controller.ClearCart(sessionId);
        
        Assert.That(result, Is.InstanceOf<ObjectResult>());
        var objectResult = result as ObjectResult;
        Assert.Multiple(() =>
        {
            Assert.That(objectResult?.StatusCode, Is.EqualTo(500));
            Assert.That(objectResult?.Value, Is.EqualTo(errMsg));
        });
    }
    
    [Test]
    public async Task GetShoppingCartTotalPrice_ReturnsOkResult_WithTotalPrice()
    {
        var sessionId = Guid.NewGuid();
        var cart = new ShoppingCart
        {
            UserId = "2",
            Id = "1",
            Items = new List<CartItem>
            {
                new CartItem { ProductId = "p1", Quantity = 2 },
                new CartItem { ProductId = "p2", Quantity = 1 }
            }
        };
        var productPrices = new Dictionary<string, decimal>
        {
            { "p1", 10m },
            { "p2", 20m }
        };
        const decimal totalPrice = 40m;

        SetupMocks(sessionId, cart.UserId, cart);
        _mockCatalogueApiClient.Setup(c => c.GetProductPrices(It.IsAny<IEnumerable<string>>())).ReturnsAsync(productPrices);
        _mockShoppingCartService.Setup(s => s.GetShoppingCartTotalPrice(It.IsAny<string>(), It.IsAny<Dictionary<string, decimal>>())).ReturnsAsync(totalPrice);
        
        var result = await _controller.GetShoppingCartTotalPrice(sessionId);
        
        Assert.IsInstanceOf<OkObjectResult>(result);
        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo(totalPrice));
    }
    
    [Test]
    public async Task GetShoppingCartTotalPrice_ReturnsNotFound_WhenCartIdIsNull()
    {
        var sessionId = Guid.NewGuid();
        var cart = new ShoppingCart
        {
            UserId = "2",
            Id = null,
            Items = new List<CartItem>()
        };
        
        SetupMocks(sessionId, cart.UserId, cart);
        
        var result = await _controller.GetShoppingCartTotalPrice(sessionId);
        
        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        var notFoundResult = result as NotFoundObjectResult;
        Assert.That(notFoundResult?.Value, Is.EqualTo($"Cart {cart.Id} not found."));
    }
    
    [Test]
    public async Task GetShoppingCartTotalPrice_ReturnsBadRequest_WhenExceptionIsThrown()
    {
        var sessionId = Guid.NewGuid();
        var cart = new ShoppingCart
        {
            UserId = "2",
            Id = "1",
            Items = new List<CartItem>()
        };
        
        SetupMocks(sessionId, cart.UserId, cart);
        _mockShoppingCartService.Setup(s => s.GetShoppingCartTotalPrice(It.IsAny<string>(), It.IsAny<Dictionary<string,decimal>>())).ThrowsAsync(new Exception("Test exception"));
        
        var result = await _controller.GetShoppingCartTotalPrice(sessionId);
        
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult?.Value, Is.EqualTo("Test exception"));
    }
    
    [Test]
    public async Task GetDetailedProductsInCart_ReturnsOkResult_WithProducts()
    {
        var sessionId = Guid.NewGuid();
        var cart = new ShoppingCart
        {
            UserId = "2",
            Id = "1",
            Items = new List<CartItem>
            {
                new CartItem { ProductId = "p1", Quantity = 2 },
                new CartItem { ProductId = "p2", Quantity = 1 }
            }
        };
        var products = new List<Product>
        {
            new Product { Id = "p1", Name = "Product 1" },
            new Product { Id = "p2", Name = "Product 2" }
        };

        SetupMocks(sessionId, cart.UserId, cart);
        _mockCatalogueApiClient.Setup(c => c.GetProductDetailsForIds(It.IsAny<IEnumerable<string>>())).ReturnsAsync(products);
        
        var result = await _controller.GetDetailedProductsInCart(sessionId);
        
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = result as OkObjectResult;
        Assert.That(okResult?.Value, Is.EqualTo(products));
    }
    
    [Test]
    public async Task GetDetailedProductsInCart_ReturnsBadRequest_WhenExceptionIsThrown()
    {
        var sessionId = Guid.NewGuid();
        var cart = new ShoppingCart
        {
            UserId = "2",
            Id = "1",
            Items = new List<CartItem>
            {
                new CartItem { ProductId = "p1", Quantity = 2 },
                new CartItem { ProductId = "p2", Quantity = 1 }
            }
        };
        SetupMocks(sessionId, cart.UserId, cart);
        _mockCatalogueApiClient.Setup(s => s.GetProductDetailsForIds(It.IsAny<IEnumerable<string>>())).ThrowsAsync(new Exception("Test exception"));
        
        var result = await _controller.GetDetailedProductsInCart(sessionId);
        
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult?.Value, Is.EqualTo("Test exception"));
    }
}