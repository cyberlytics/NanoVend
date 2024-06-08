namespace CRM_API.QueryHandlers;

/// <summary>
/// Creates Session Ids
/// </summary>
public class GetSessionIdQueyHandler
{
    public GetSessionIdQueyHandler()
    {
        
    }
    public Guid handle()
    {
        return Guid.NewGuid();
    }
}