using System.Text.Json;

namespace OrderProcessingAPI.Api;

public class CrmApiClient
{
    private readonly HttpClient _httpClient;
    private string _baseUrl = "http://nanovend-crm.eu-central-1.elasticbeanstalk.com/";

    public CrmApiClient()
    {
        _httpClient = new HttpClient();
    }

    public async Task<string> getUserId(string sessionId)
    {
        string requestUri = _baseUrl + "UserManagement/SessionDetails/" + sessionId;
        var response = await _httpClient.GetAsync(requestUri);
        if (response.IsSuccessStatusCode)
        {
            // TODO userId aus JSON rauslesen
            var content = await response.Content.ReadAsStringAsync();
            using (JsonDocument doc = JsonDocument.Parse(content))
            {
                if (doc.RootElement.TryGetProperty("userId", out JsonElement userIdValue))
                {
                    return userIdValue.GetString();
                }
                else
                {
                    throw new Exception("UserId not found in the JSON response.");
                }
            }
            // return content;
        }
        else
        {
            // TODO Exception throw
            throw new HttpRequestException($"Failed to retrieve session details. Status code: {response.StatusCode}");
        }
    }
}