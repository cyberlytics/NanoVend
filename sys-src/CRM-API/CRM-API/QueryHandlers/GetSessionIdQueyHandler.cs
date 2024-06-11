namespace CRM_API.QueryHandlers;

/// <summary>
/// Creates Session Ids
/// </summary>
public class GetSessionIdQueyHandler
{
    public GetSessionIdQueyHandler()
    {
        
    }
    public async Task<Guid> handle()
    {
        return Guid.NewGuid();
    }
}