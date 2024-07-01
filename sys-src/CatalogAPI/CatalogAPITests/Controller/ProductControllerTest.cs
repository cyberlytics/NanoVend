using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CatalogAPI;
using CatalogAPI.Api.CRM;
using CatalogAPI.Controllers;
using CatalogAPI.DBLayer;
using CatalogAPI.Models;
using CatalogAPI.Parameters;
using CatalogAPI.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using Moq;
using NUnit.Framework;

namespace CatalogAPITests.Controller;

[TestFixture]
[TestOf(typeof(ProductController))]
public class ProductControllerTest
{
    private Mock<IDbLayer> _mockDbLayer;
    private Mock<IProductService> _mockProductService;
    private Mock<ILogger<ProductService>> _mockLogger;
    private Mock<ICrmApiClient> _mockCrmApiClient;
    private ProductController _productController;
    
    [SetUp]
    public void Setup()
    {
        _mockDbLayer = new Mock<IDbLayer>();
        _mockProductService = new Mock<IProductService>();
        _mockLogger = new Mock<ILogger<ProductService>>();
        _mockCrmApiClient = new Mock<ICrmApiClient>();
        _productController = new ProductController(_mockLogger.Object, _mockProductService.Object, _mockCrmApiClient.Object);
    }
    
    [Test]
    public async Task AddProduct_ReturnsSuccessful()
    {
        // Arrange
        var expectedProduct = new Product(){Name = "Test Product", Manufacturer = "Test Manufacturer", Price = 100};
        _mockDbLayer.Setup(x => x.Get(It.IsAny<FilterDefinition<Product>>())).ReturnsAsync(new List<Product>());
        _mockDbLayer.Setup(x => x.Create(It.IsAny<Product>())).ReturnsAsync(expectedProduct);
        _mockProductService.Setup(x => x.CreateProductAsync(It.IsAny<Product>())).ReturnsAsync(expectedProduct);
        _mockCrmApiClient.Setup(x => x.GetRole(It.IsAny<string>())).ReturnsAsync(1);
        Guid guid = Guid.NewGuid();
        
        
        // Act
        var result = await _productController.AddProduct(expectedProduct,guid);
        
        // Assert
        Assert.That(result, Is.InstanceOf<CreatedAtActionResult>());
        var createdResult = (CreatedAtActionResult) result;
        Assert.That(createdResult.Value, Is.EqualTo(expectedProduct));
        Assert.Multiple(() =>
            {
                Assert.That(createdResult.StatusCode, Is.EqualTo(201));
                Assert.That(createdResult.ActionName, Is.EqualTo(nameof(ProductController.AddProduct)));
            }
            );
    }

    [Test]
    public async Task AddProduct_ReturnsNotAuthorized()
    {
        // Arrange
        var expectedProduct = new Product(){Name = "Test Product", Manufacturer = "Test Manufacturer", Price = 100};
        _mockDbLayer.Setup(x => x.Get(It.IsAny<FilterDefinition<Product>>())).ReturnsAsync(new List<Product>());
        _mockDbLayer.Setup(x => x.Create(It.IsAny<Product>())).ReturnsAsync(expectedProduct);
        _mockProductService.Setup(x => x.CreateProductAsync(It.IsAny<Product>())).ReturnsAsync(expectedProduct);
        _mockCrmApiClient.Setup(x => x.GetRole(It.IsAny<string>())).ReturnsAsync(0);
        Guid guid = Guid.NewGuid();
        
        
        // Act
        var result = await _productController.AddProduct(expectedProduct,guid);
        
        // Assert
        Assert.That(result, Is.InstanceOf<UnauthorizedObjectResult>());
        var createdResult = (UnauthorizedObjectResult) result;
        Assert.That(createdResult.StatusCode, Is.EqualTo(401));
    }

    [Test]
    public async Task AddProduct_ReturnsDuplicate()
    {
        // Arrange
        var expectedProduct = new Product(){Name = "Test Product", Manufacturer = "Test Manufacturer", Price = 100};
        _mockDbLayer.Setup(x => x.Get(It.IsAny<FilterDefinition<Product>>())).ReturnsAsync([expectedProduct]);
        _mockDbLayer.Setup(x => x.Create(It.IsAny<Product>())).ThrowsAsync(new InvalidOperationException("Product already exists"));
        _mockProductService.Setup(x => x.CreateProductAsync(It.IsAny<Product>())).ThrowsAsync(new InvalidOperationException("Product already exists"));
        _mockCrmApiClient.Setup(x => x.GetRole(It.IsAny<string>())).ReturnsAsync(1);
        Guid guid = Guid.NewGuid();
        // Act
        var result = await _productController.AddProduct(expectedProduct,guid);
        
        // Assert
        Assert.That(result, Is.InstanceOf<ConflictObjectResult>());
        var conflictResult = (ConflictObjectResult) result;
        Assert.That(conflictResult.Value, Is.EqualTo("Product already exists"));
        Assert.That(conflictResult.StatusCode, Is.EqualTo(409));
    }

    [Test]
    public async Task GetProductById_ReturnsNotFound()
    {
        // Arrange
        _mockProductService.Setup(x => x.GetProductAsync(It.IsAny<string>())).ThrowsAsync(new InvalidOperationException("Product not found"));
        
        // Act
        var result = await _productController.GetProduct("1");
        
        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
    }

    [Test]
    public async Task GetProductById_Success()
    {
        // Arrange
        var expectedProduct = new Product(){Name = "Test Product", Manufacturer = "Test Manufacturer", Price = 100};
        _mockProductService.Setup(x => x.GetProductAsync(It.IsAny<string>())).ReturnsAsync(expectedProduct);
        
        // Act
        var result = await _productController.GetProduct("1");
        var okResult = (OkObjectResult) result;
        
        // Assert
        Assert.That(okResult.Value, Is.EqualTo(expectedProduct));
    }

    [Test]
    public async Task GetProductByFilter_Success()
    {
        // Arrange
        var expectedProduct = new Product(){Name = "Test Product", Manufacturer = "Test Manufacturer", Price = 100};
        var expectedProducts = new List<Product>(){expectedProduct};
        _mockProductService.Setup(x => x.GetProductsAsync(It.IsAny<ProductSearchParameter>())).ReturnsAsync(expectedProducts);
        
        // Act
        var result = await _productController.Get(new ProductSearchParameter(){Category = "Test Category",Listed = true, Manufacturer = "Test Manufacturer", MaxPrice = 100, MinPrice = 50, Name = "Test Product"});
        var okResult = (OkObjectResult) result;
        
        // Assert
        Assert.That(okResult.Value, Is.EqualTo(expectedProducts));
    }

    [Test]
    public async Task GetProductByFilter_Failure()
    {
        // Arrange
        _mockProductService.Setup(x => x.GetProductsAsync(It.IsAny<ProductSearchParameter>())).ThrowsAsync(new InvalidOperationException("No products found"));
        
        // Act
        var result = await _productController.Get(new ProductSearchParameter());
        
        // Assert
        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }
    
    [Test]
    public async Task GetAllProducts_Success()
    {
        // Arrange
        var expectedProduct = new Product(){Name = "Test Product", Manufacturer = "Test Manufacturer", Price = 100};
        var expectedProducts = new List<Product>(){expectedProduct};
        _mockProductService.Setup(x => x.GetProductsAsync(It.IsAny<ProductSearchParameter>())).ReturnsAsync(expectedProducts);
        
        // Act
        var result = await _productController.GetAllProducts();
        var okResult = (OkObjectResult) result;
        
        // Assert
        Assert.That(okResult.Value, Is.EqualTo(expectedProducts));
        _mockProductService.Verify(service => service.GetProductsAsync(It.IsAny<ProductSearchParameter>()), Times.Once);
    }
    
    [Test]
    public async Task GetAllProducts_Failure()
    {
        // Arrange
        _mockProductService.Setup(x => x.GetProductsAsync(It.IsAny<ProductSearchParameter>())).ThrowsAsync(new InvalidOperationException("No products found"));
        
        // Act
        var result = await _productController.GetAllProducts();
        
        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
    }
    
    [Test]
    public async Task UpdateProduct_Success()
    {
        // Arrange
        var expectedProduct = new Product(){Name = "Test Product", Manufacturer = "Test Manufacturer", Price = 100};
        _mockProductService.Setup(x => x.UpdateProductAsync(It.IsAny<string>(), It.IsAny<ProductUpdateParameter>())).ReturnsAsync(expectedProduct);
        _mockCrmApiClient.Setup(x => x.GetRole(It.IsAny<string>())).ReturnsAsync(1);
        
        // Act
        var result = await _productController.UpdateProduct("1", new ProductUpdateParameter(), authentication:new Guid());
        var okResult = (OkObjectResult) result;
        
        // Assert
        Assert.That(okResult.Value, Is.EqualTo(expectedProduct));
    }

    [Test]
    public async Task UpdateProduct_Failure()
    {
        //Arrange
        _mockProductService.Setup(x => x.UpdateProductAsync(It.IsAny<string>(), It.IsAny<ProductUpdateParameter>())).ThrowsAsync(new InvalidOperationException("Product not found"));
        _mockCrmApiClient.Setup(x => x.GetRole(It.IsAny<string>())).ReturnsAsync(1);
        
        
        //Act
        var result = await _productController.UpdateProduct("1", new ProductUpdateParameter(), authentication:new Guid());
        //Assert
        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
    }

    [Test]
    public async Task UpdateProduct_Unauthorized()
    {
        // Arrange
        _mockCrmApiClient.Setup(x => x.GetRole(It.IsAny<string>())).ReturnsAsync(0);
        
        // Act
        var result = await _productController.UpdateProduct("1", new ProductUpdateParameter(), authentication:new Guid());
        
        // Assert
        Assert.That(result, Is.InstanceOf<UnauthorizedObjectResult>());
    }

    [Test]
    public async Task RemoveProduct_Success()
    {
        // Arrange
        _mockProductService.Setup(x => x.RemoveProductAsync(It.IsAny<string>())).ReturnsAsync(true);
        _mockCrmApiClient.Setup(x => x.GetRole(It.IsAny<string>())).ReturnsAsync(1);
        
        // Act
        var result = await _productController.RemoveProduct("1", Guid.NewGuid());
        var okResult = (AcceptedResult) result;
        
        // Assert
        Assert.That(okResult.StatusCode, Is.EqualTo(202));
    }
    
    [Test]
    public async Task RemoveProduct_Failure()
    {
        // Arrange
        _mockProductService.Setup(x => x.RemoveProductAsync(It.IsAny<string>())).ReturnsAsync(false);
        _mockCrmApiClient.Setup(x => x.GetRole(It.IsAny<string>())).ReturnsAsync(1);
        
        // Act
        var result = await _productController.RemoveProduct("1", Guid.NewGuid());
        
        // Assert
        Assert.That(result, Is.InstanceOf<BadRequestResult>());
    }
    
    [Test]
    public async Task RemoveProduct_KeyFailure()
    {
        // Arrange
        _mockProductService.Setup(x => x.RemoveProductAsync(It.IsAny<string>())).ThrowsAsync(new KeyNotFoundException("Product not found"));
        _mockCrmApiClient.Setup(x => x.GetRole(It.IsAny<string>())).ReturnsAsync(1);
        
        // Act
        var result = await _productController.RemoveProduct("1", Guid.NewGuid());
        
        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
    }
    
    [Test]
    public async Task RemoveProduct_Unauthorized()
    {
        // Arrange
        _mockCrmApiClient.Setup(x => x.GetRole(It.IsAny<string>())).ReturnsAsync(0);
        
        // Act
        var result = await _productController.RemoveProduct("1", Guid.NewGuid());
        
        // Assert
        Assert.That(result, Is.InstanceOf<UnauthorizedObjectResult>());
    }

    [Test]
    public async Task UpdateStock_Success()
    {
        // Arrange
        _mockProductService.Setup(x => x.UpdateStockAsync(It.IsAny<string>(), It.IsAny<uint>())).ReturnsAsync(true);
        _mockCrmApiClient.Setup(x => x.GetRole(It.IsAny<string>())).ReturnsAsync(1);
        var guid = Guid.NewGuid();
        
        // Act
        var result = await _productController.UpdateStock(guid.ToString(), 2, Guid.NewGuid());
        
        // Assert
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult) result;
        Assert.That(okResult.Value, Is.True);
        _mockProductService.Verify(service => 
            service.UpdateStockAsync(guid.ToString(), 2), Times.Once);
    }
    
    [Test]
    public async Task UpdateStock_Unauthorized()
    {
        // Arrange
        _mockProductService.Setup(x => x.UpdateStockAsync(It.IsAny<string>(), It.IsAny<uint>())).ReturnsAsync(true);
        _mockCrmApiClient.Setup(x => x.GetRole(It.IsAny<string>())).ReturnsAsync(0);
        Guid guid = Guid.NewGuid();
        
        // Act
        var result = await _productController.UpdateStock(guid.ToString(), 2, Guid.NewGuid());
        
        // Assert
        Assert.That(result, Is.InstanceOf<UnauthorizedObjectResult>());
        var unauthorizedResult = (UnauthorizedObjectResult) result;
        Assert.That(unauthorizedResult.StatusCode, Is.EqualTo(401));
    }

    [Test]
    public async Task UpdateStock_Failure()
    {
        // Arrange
        _mockProductService.Setup(x => x.UpdateStockAsync(It.IsAny<string>(), It.IsAny<uint>())).ThrowsAsync(new InvalidOperationException("Product not found"));
        _mockCrmApiClient.Setup(x => x.GetRole(It.IsAny<string>())).ReturnsAsync(1);
        Guid guid = Guid.NewGuid();
        
        // Act
        var result = await _productController.UpdateStock(guid.ToString(), 2, Guid.NewGuid());
        
        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        var notFoundResult = (NotFoundObjectResult) result;
        Assert.That(notFoundResult.StatusCode, Is.EqualTo(404));
    }
}