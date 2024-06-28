using System.Text.Json;
using OrderProcessingAPI.Api.Catalogue.Models;

namespace OrderProcessingAPI.Api.Catalogue;

public class CatalogueApiClient : ICatalogueApiClient
{
    private HttpClient _httpClient;
    
    /// <summary>
    /// URL of Catalogue API deployed on AWS ElasticBeanstalk
    /// </summary>
    private const string BaseUrl = "http://http://nanovend-catalog-api.eu-central-1.elasticbeanstalk.com/";

    public CatalogueApiClient()
    {
        _httpClient = new HttpClient();
    }
    
    public void SetHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    
    /// <summary>
    /// Gets the product details for the given productId
    /// </summary>
    /// <param name="productId">Id of the product</param>
    /// <returns>The product details corresponding to the given productId</returns>
    /// <exception cref="Exception">If the productId is not found in the JSON response</exception>
    /// <exception cref="HttpRequestException">If the product details cannot be retrieved</exception>
    public async Task<Product> GetProductDetails(string productId)
    {
        var requestUri = BaseUrl + "/Product/Query/" + productId;
        var response = await _httpClient.GetAsync(requestUri);
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            var product = JsonSerializer.Deserialize<Product>(content);
            if (product != null)
            {
                return product;
            }
            throw new Exception("Product details not found in the JSON response.");
        }
        throw new HttpRequestException($"Failed to retrieve product details. Status code: {response.StatusCode}");
    }
    
    
    /// <summary>
    /// Sends a request to the Catalogue API to get the prices of the products with the given productIds
    /// </summary>
    /// <param name="productIds">Ids of the products</param>
    /// <returns>A dictionary with the productId as key and the corresponding price as value</returns>
    /// <exception cref="HttpRequestException">When no details for the product could be retrieved</exception>
    public async Task<Dictionary<string, decimal>> GetProductPrices(IEnumerable<string> productIds)
    {
        var prices = new Dictionary<string, decimal>();

        foreach (var productId in productIds)
        {
            var requestUri = BaseUrl + "/Product/Query/" + productId;
            var response = await _httpClient.GetAsync(requestUri);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var product = JsonSerializer.Deserialize<Product>(content);
                if (product != null)
                {
                    prices[productId] = product.Price;
                }
            }
            else
            {
                throw new HttpRequestException($"Failed to retrieve product details for ID {productId}. Status code: {response.StatusCode}");
            }
        }
        return prices;
    }

    public async Task<List<Product>> GetProductDetailsForIds(IEnumerable<string> productIds)
    {
        var tasks = productIds.Select(GetProductDetails);
        var products = await Task.WhenAll(tasks);
        return products.ToList();
    }
}