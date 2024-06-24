using System.Net;
using Moq;
using Moq.Protected;
using OrderProcessingAPI.Api;
using OrderProcessingAPI.Api.CRM;

namespace OrderProcessingTests;

[TestFixture]
public class CrmApiClientTests
{
    private CrmApiClient _apiClient;
    private Mock<HttpMessageHandler> _mockHandler;
    private HttpClient _httpClient;

    [SetUp]
    public void Setup()
    {
        _mockHandler = new Mock<HttpMessageHandler>();
        _mockHandler.Protected() // Using Protected() because SendAsync is a protected method in HttpMessageHandler
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync", 
                ItExpr.IsAny<HttpRequestMessage>(), 
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("{\"userId\":\"testUser\"}")
            });
        _httpClient = new HttpClient(_mockHandler.Object);
        _apiClient = new CrmApiClient();
        _apiClient.SetHttpClient(_httpClient);
    }

    [Test]
    public async Task GetUserId_ShouldReturnUserId_WhenApiResponseIsSuccessful()
    {
        const string sessionId = "validSessionId";
        
        var result = await _apiClient.GetUserId(sessionId);
        
        Assert.That(result, Is.EqualTo("testUser"));
    }

    [Test]
    public void GetUserId_ShouldThrowHttpRequestException_WhenApiResponseIsUnsuccessful()
    {
        _mockHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.BadRequest,
                Content = new StringContent("Exception")
            });

        const string sessionId = "invalidSessionId";
        
        Assert.ThrowsAsync<HttpRequestException>(() => _apiClient.GetUserId(sessionId));
    }
    
    [Test]
    public void GetRole_ShouldReturnRole_WhenApiResponseIsSuccessful()
    {
        _mockHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("{\"role\":1}")
            });

        const string sessionId = "validSessionId";
        
        var result = _apiClient.GetRole(sessionId).Result;
        
        Assert.That(result, Is.EqualTo(1));
    }
}