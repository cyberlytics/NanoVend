using System.Net;
using System.Text.Json;
using Moq;
using Moq.Protected;
using OrderProcessingAPI.Api.Catalogue;
using OrderProcessingAPI.Api.Catalogue.Models;

namespace OrderProcessingTests;

[TestFixture]
public class CatalogueApiClientTests
{
    private Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private HttpClient _httpClient;
    private CatalogueApiClient _catalogueApiClient;

    [SetUp]
    public void SetUp()
    {
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_mockHttpMessageHandler.Object);
        _catalogueApiClient = new CatalogueApiClient();
        _catalogueApiClient.SetHttpClient(_httpClient);
    }

    [Test]
    public async Task GetProductDetails_ShouldReturnProduct_WhenProductDetailsAreRetrievedSuccessfully()
    {
        const string productId = "existingProductId";
        var expectedProduct = new Product
        {
            Id = productId,
            Name = "Test Product",
            Price = 100m,
        };
        var responseContent = JsonSerializer.Serialize(expectedProduct);

        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(responseContent)
            });
        
        var product = await _catalogueApiClient.GetProductDetails(productId);
        
        Assert.That(product, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(product.Id, Is.EqualTo(expectedProduct.Id));
            Assert.That(product.Name, Is.EqualTo(expectedProduct.Name));
            Assert.That(product.Price, Is.EqualTo(expectedProduct.Price));
        });
    }

    [Test]
    public void GetProductDetails_ShouldThrowHttpRequestException_WhenRequestFails()
    {
        const string productId = "nonExistingProductId";

        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.NotFound
            });
        
        var ex = Assert.ThrowsAsync<HttpRequestException>(() => _catalogueApiClient.GetProductDetails(productId));
        Assert.That(ex.Message, Is.EqualTo("Failed to retrieve product details. Status code: NotFound"));
    }
    
    [Test]
    public async Task GetProductPrices_ShouldReturnDictionary_WhenProductPricesAreRetrievedSuccessfully()
    {
        var productIds = new List<string> { "productId1", "productId2" };
        var expectedPrices = new Dictionary<string, decimal>
        {
            { "productId1", 100m },
            { "productId2", 200m }
        };

        foreach (var productId in productIds)
        {
            var product = new Product
            {
                Id = productId,
                Price = expectedPrices[productId]
            };
            var responseContent = JsonSerializer.Serialize(product);

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.RequestUri!.ToString().Contains(productId)),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(responseContent)
                });
        }

        var prices = await _catalogueApiClient.GetProductPrices(productIds);
        
        Assert.That(prices, Is.Not.Null);
        Assert.That(prices, Has.Count.EqualTo(expectedPrices.Count));
        foreach (var productId in productIds)
        {
            Assert.That(prices[productId], Is.EqualTo(expectedPrices[productId]));
        }
    }

    [Test]
    public void GetProductPrices_ShouldThrowHttpRequestException_WhenRequestFails()
    {
        var productIds = new List<string> { "productId1", "productId2" };

        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.NotFound
            });
        
        var ex = Assert.ThrowsAsync<HttpRequestException>(() => _catalogueApiClient.GetProductPrices(productIds));
        Assert.That(ex.Message, Is.EqualTo("Failed to retrieve product details for ID productId1. Status code: NotFound"));
    }
}