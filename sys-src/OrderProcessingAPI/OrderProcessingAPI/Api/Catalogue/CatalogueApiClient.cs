namespace OrderProcessingAPI.Api.Catalogue;

public class CatalogueApiClient : ICatalogueApiClient
{
    private HttpClient _httpClient;
    
    /// <summary>
    /// URL of Catalogue API deployed on AWS ElasticBeanstalk
    /// </summary>
    private const string BaseUrl = "http://catalogapi-env.eba-82tgdc7d.eu-central-1.elasticbeanstalk.com/";

    public CatalogueApiClient()
    {
        _httpClient = new HttpClient();
    }
    
    public void SetHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    
    public async Task<string> GetProductDetails(string productId)
    {
        // TODO custom data structure for product
        // TODO extract product details from JSON response and input into custom data structure
        var requestUri = BaseUrl + "Product/" + productId;
        var response = await _httpClient.GetAsync(requestUri);
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadAsStringAsync();
        }
        throw new HttpRequestException($"Failed to retrieve product details. Status code: {response.StatusCode}");
    }
}