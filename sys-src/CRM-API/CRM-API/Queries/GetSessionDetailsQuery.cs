namespace CRM_API.Queries;

/// <summary>
/// Get Session Details Query
/// </summary>
public class GetSessionDetailsQuery
{
    /// <summary>
    /// Session Id
    /// </summary>
    public Guid SessionId { get; init; }
    
    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="sessionId"></param>
    public GetSessionDetailsQuery(Guid sessionId)
    {
        this.SessionId = sessionId;
    }
}