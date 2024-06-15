namespace OrderProcessingAPI.Api.CRM;

public interface ICrmApiClient
{ 
    Task<string> GetUserId(string sessionId);
}