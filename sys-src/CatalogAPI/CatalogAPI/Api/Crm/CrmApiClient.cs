using System.Text.Json;
using CatalogAPI;
using System.Text.Json;
using CatalogAPI.Api.CRM;

namespace CatalogAPI.Api.CRM;

public interface ICrmApiClient
{ 
    Task<string> GetUserId(string sessionId);
    Task<int> GetRole(string sessionId);
}

public enum Role
{
    User,
    Seller,
    Administrator
}

/// <summary>
/// Communication with the CRM API
/// </summary>


/// <summary>
/// Communication with the CRM API
/// </summary>
public class CrmApiClient : ICrmApiClient
{
    private HttpClient _httpClient;
    /// <summary>
    /// URL of the CRM API deployed on AWS ElasticBeanstalk
    /// </summary>
    private const string BaseUrl = "http://nanovend-crm.eu-central-1.elasticbeanstalk.com/";

    public CrmApiClient()
    {
        _httpClient = new HttpClient();
    }
    
    public void SetHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    
    private async Task<T> GetSessionDetail<T>(string sessionId, string propertyName)
    {
        var requestUri = BaseUrl + "UserManagement/SessionDetails/" + sessionId;
        var response = await _httpClient.GetAsync(requestUri);
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(content);
            if (doc.RootElement.TryGetProperty(propertyName, out var propertyValue))
            {
                if (typeof(T) == typeof(string))
                {
                    return (T)(object)(propertyValue.GetString() ?? string.Empty);
                }
                else if (typeof(T) == typeof(int))
                {
                    return (T)(object)propertyValue.GetInt32();
                }
                else
                {
                    throw new ArgumentException("Unsupported property type.");
                }
            }
            throw new Exception($"{propertyName} not found in the JSON response.");
        }
        throw new HttpRequestException($"Failed to retrieve session details. Status code: {response.StatusCode}");
    }
    
    public async Task<string> GetUserId(string sessionId)
    {
        return await GetSessionDetail<string>(sessionId, "userId");
    }

    public async Task<int> GetRole(string sessionId)
    {
        return await GetSessionDetail<int>(sessionId, "role");
    }
}