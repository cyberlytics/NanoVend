using System.Text.Json;
using CatalogAPI;

namespace CatalogAPI.Api.CRM;

public interface ICrmApiClient
{ 
    Task<string> GetUserId(string sessionId);
    Task<int> GetUserRole(string sessionId);
}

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
    

    /// <summary>
    /// Gets the userId for the given sessionId
    /// </summary>
    /// <param name="sessionId">Id of the current session</param>
    /// <returns>The user id corresponding to the given sessionId</returns>
    /// <exception cref="Exception">If the userId is not found in the JSON response</exception>
    /// <exception cref="HttpRequestException">If the session details cannot be retrieved</exception>
    public async Task<string> GetUserId(string sessionId)
    {
        var requestUri = BaseUrl + "UserManagement/SessionDetails/" + sessionId;
        var response = await _httpClient.GetAsync(requestUri);
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(content);
            if (doc.RootElement.TryGetProperty("userId", out var userIdValue))
            {
                return userIdValue.GetString() ?? string.Empty;
            }
            throw new Exception("UserId not found in the JSON response.");
        }
        throw new HttpRequestException($"Failed to retrieve session details. Status code: {response.StatusCode}");
    }
    
    public async Task<int> GetUserRole(string sessionId)
    {
        var requestUri = BaseUrl + "UserManagement/SessionDetails/" + sessionId;
        var response = await _httpClient.GetAsync(requestUri);
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(content);
            if (doc.RootElement.TryGetProperty("role", out var roleValue))
            {
                return roleValue.GetInt16();
            }
            throw new Exception("Role not found in the JSON response.");
        }
        throw new HttpRequestException($"Failed to retrieve session details. Status code: {response.StatusCode}");
    }
}