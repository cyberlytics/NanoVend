using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using OrderProcessingAPI.Controllers;
using OrderProcessingAPI.Models;
using OrderProcessingAPI.Models.Dtos;
using OrderProcessingAPI.Service;

namespace OrderProcessingTests;

[TestFixture]
public class OrderControllerTests
{
    private Mock<IOrderService> _mockOrderService;
    private Mock<ILogger<OrderController>> _mockLogger;
    private OrderController _orderController;

    [SetUp]
    public void SetUp()
    {
        _mockOrderService = new Mock<IOrderService>();
        _mockLogger = new Mock<ILogger<OrderController>>();
        _orderController = new OrderController(_mockOrderService.Object, _mockLogger.Object);
    }

    [Test]
    public async Task CreateOrder_ShouldReturnCreatedAtActionResult_WhenOrderIsCreatedSuccessfully()
    {
        const string cartId = "cartId";
        const string shippingOptionId = "shippingOptionId";
        var order = new Order
        {
            Id = "orderId",
            CustomerId = "customerId",
            Items = new List<OrderProduct>(),
            ShippingOption = new ShippingOption { Price = 5, Name = "test", DeliveryDays = 3 },
            Status = OrderStatus.Pending,
            OrderDate = DateTime.UtcNow,
            TotalPrice = 100m
        };

        _mockOrderService.Setup(s => s.CreateOrderFromCartAsync(cartId, shippingOptionId))
            .ReturnsAsync(order);
        
        var result = await _orderController.CreateOrder(cartId, shippingOptionId);
        
        Assert.That(result, Is.InstanceOf<CreatedAtActionResult>());
        var createdResult = result as CreatedAtActionResult;
        Assert.That(createdResult, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(createdResult.ActionName, Is.EqualTo(nameof(OrderController.GetOrderById)));
            Assert.That(createdResult.RouteValues?["id"], Is.EqualTo(order.Id));
            Assert.That(createdResult.Value, Is.EqualTo(order));
        });
    }

    [Test]
    public async Task CreateOrder_ShouldReturnBadRequest_WhenExceptionIsThrown()
    {
        const string cartId = "cartId";
        const string shippingOptionId = "shippingOptionId";
        const string exceptionMessage = "Error creating order";

        _mockOrderService.Setup(s => s.CreateOrderFromCartAsync(cartId, shippingOptionId))
            .ThrowsAsync(new Exception(exceptionMessage));
        
        var result = await _orderController.CreateOrder(cartId, shippingOptionId);
        
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult, Is.Not.Null);
        Assert.That(badRequestResult.Value, Is.EqualTo(exceptionMessage));
    }
    
    [Test]
    public async Task GetOrderById_ShouldReturnOkObjectResult_WhenOrderIsFound()
    {
        const string orderId = "existingOrderId";
        var order = new Order
        {
            Id = orderId,
            CustomerId = "customerId",
            Items = new List<OrderProduct>(),
            ShippingOption = new ShippingOption { Price = 5, Name = "test", DeliveryDays = 3 },
            Status = OrderStatus.Pending,
            OrderDate = DateTime.UtcNow,
            TotalPrice = 100m
        };

        _mockOrderService.Setup(s => s.GetOrderById(orderId))
            .ReturnsAsync(order);
        
        var result = await _orderController.GetOrderById(orderId);
        
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = result as OkObjectResult;
        Assert.That(okResult, Is.Not.Null);
        Assert.That(okResult.Value, Is.EqualTo(order));
    }

    [Test]
    public async Task GetOrderById_ShouldReturnNotFound_WhenOrderIsNotFound()
    {
        const string orderId = "nonExistingOrderId";
        const string exceptionMessage = "Order not found with id: " + orderId;

        _mockOrderService.Setup(s => s.GetOrderById(orderId))
            .ThrowsAsync(new KeyNotFoundException(exceptionMessage));
        
        var result = await _orderController.GetOrderById(orderId);
        
        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        var notFoundResult = result as NotFoundObjectResult;
        Assert.That(notFoundResult, Is.Not.Null);
        Assert.That(notFoundResult.Value, Is.EqualTo(exceptionMessage));
    }

    [Test]
    public async Task GetOrderById_ShouldReturnBadRequest_WhenExceptionIsThrown()
    {
        const string orderId = "existingOrderId";
        const string exceptionMessage = "An unexpected error occurred.";

        _mockOrderService.Setup(s => s.GetOrderById(orderId))
            .ThrowsAsync(new Exception(exceptionMessage));
        
        var result = await _orderController.GetOrderById(orderId);
        
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult, Is.Not.Null);
        Assert.That(badRequestResult.Value, Is.EqualTo($"An error occurred: {exceptionMessage}"));
    }
    
    
    [Test]
    public async Task ApplyShippingOption_ShouldReturnOkResult_WhenShippingOptionIsAppliedSuccessfully()
    {
        const string orderId = "orderId";
        const string shippingOptionId = "shippingOptionId";

        _mockOrderService.Setup(s => s.ApplyShippingOption(orderId, shippingOptionId))
            .Returns(Task.CompletedTask);
        
        var result = await _orderController.ApplyShippingOption(orderId, shippingOptionId);
        
        Assert.That(result, Is.InstanceOf<OkResult>());
    }

    [Test]
    public async Task ApplyShippingOption_ShouldReturnBadRequest_WhenExceptionIsThrown()
    {
        const string orderId = "orderId";
        const string shippingOptionId = "shippingOptionId";
        const string exceptionMessage = "Error applying shipping option";

        _mockOrderService.Setup(s => s.ApplyShippingOption(orderId, shippingOptionId))
            .ThrowsAsync(new Exception(exceptionMessage));
        
        var result = await _orderController.ApplyShippingOption(orderId, shippingOptionId);
        
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult, Is.Not.Null);
        Assert.That(badRequestResult.Value, Is.EqualTo(exceptionMessage));
    }
    
    [Test]
    public async Task UpdateOrderStatus_ShouldReturnOkResult_WhenOrderStatusIsUpdatedSuccessfully()
    {
        const string orderId = "orderId";
        const OrderStatus newStatus = OrderStatus.Shipped;

        _mockOrderService.Setup(s => s.UpdateOrderStatus(orderId, newStatus))
            .Returns(Task.CompletedTask);
        
        var result = await _orderController.UpdateOrderStatus(orderId, newStatus);
        
        Assert.That(result, Is.InstanceOf<OkResult>());
    }

    [Test]
    public async Task UpdateOrderStatus_ShouldReturnBadRequest_WhenExceptionIsThrown()
    {
        const string orderId = "orderId";
        const OrderStatus newStatus = OrderStatus.Shipped;
        const string exceptionMessage = "Error updating order status";

        _mockOrderService.Setup(s => s.UpdateOrderStatus(orderId, newStatus))
            .ThrowsAsync(new Exception(exceptionMessage));
        
        var result = await _orderController.UpdateOrderStatus(orderId, newStatus);
        
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult, Is.Not.Null);
        Assert.That(badRequestResult.Value, Is.EqualTo(exceptionMessage));
    }
    
    [Test]
    public async Task GetOrderDetails_ShouldReturnOkObjectResult_WhenOrderDetailsAreRetrievedSuccessfully()
    {
        const string orderId = "existingOrderId";
        var orderDetails = new OrderDetailDto
        {
            OrderId = orderId,
            UserId = "testUserId",
            Items = new List<ProductDetailDto>(),
            ShippingCost = 5,
            TotalPrice = 100
        };

        _mockOrderService.Setup(s => s.GetOrderDetails(orderId))
            .ReturnsAsync(orderDetails);
        
        var result = await _orderController.GetOrderDetails(orderId);
        
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = result as OkObjectResult;
        Assert.That(okResult, Is.Not.Null);
        Assert.That(okResult.Value, Is.EqualTo(orderDetails));
    }

    [Test]
    public async Task GetOrderDetails_ShouldReturnBadRequest_WhenExceptionIsThrown()
    {
        const string orderId = "existingOrderId";
        const string exceptionMessage = "Error getting order details";

        _mockOrderService.Setup(s => s.GetOrderDetails(orderId))
            .ThrowsAsync(new Exception(exceptionMessage));
        
        var result = await _orderController.GetOrderDetails(orderId);
        
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult, Is.Not.Null);
        Assert.That(badRequestResult.Value, Is.EqualTo(exceptionMessage));
    }
    
    [Test]
    public async Task EstimateDeliveryDate_ShouldReturnOkObjectResult_WhenDeliveryDateIsEstimatedSuccessfully()
    {
        const string orderId = "existingOrderId";
        var estimatedDeliveryDate = DateTime.UtcNow.AddDays(5);

        _mockOrderService.Setup(s => s.EstimateDeliveryDate(orderId))
            .ReturnsAsync(estimatedDeliveryDate);

        var result = await _orderController.EstimateDeliveryDate(orderId);
        
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = result as OkObjectResult;
        Assert.That(okResult, Is.Not.Null);
        Assert.That(okResult.Value, Is.Not.Null);
        var resultValue = okResult.Value.GetType().GetProperty("EstimatedDeliveryDate")?.GetValue(okResult.Value, null);
        Assert.That(resultValue, Is.EqualTo(estimatedDeliveryDate));
    }

    [Test]
    public async Task EstimateDeliveryDate_ShouldReturnBadRequest_WhenExceptionIsThrown()
    {
        const string orderId = "existingOrderId";
        const string exceptionMessage = "Error estimating delivery date";

        _mockOrderService.Setup(s => s.EstimateDeliveryDate(orderId))
            .ThrowsAsync(new Exception(exceptionMessage));
        
        var result = await _orderController.EstimateDeliveryDate(orderId);
        
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        var badRequestResult = result as BadRequestObjectResult;
        Assert.That(badRequestResult, Is.Not.Null);
        Assert.That(badRequestResult.Value, Is.EqualTo(exceptionMessage));
    }
}