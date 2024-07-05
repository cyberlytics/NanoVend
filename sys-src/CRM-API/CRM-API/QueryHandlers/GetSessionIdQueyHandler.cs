namespace CRM_API.QueryHandlers;

/// <summary>
/// Creates Session Ids
/// </summary>
public class GetSessionIdQueyHandler
{
    /// <summary>
    /// Creates a new Session Id
    /// </summary>
    /// <returns></returns>
    public Guid Handle()
    {
        return Guid.NewGuid();
    }
}