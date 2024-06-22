namespace CRM_API.Queries;

public class GetSessionDetailsQuery
{
    public Guid SessionId { get; init; }
    
    public GetSessionDetailsQuery()
    {
    }
    public GetSessionDetailsQuery(Guid sessionId)
    {
        this.SessionId = sessionId;
    }
}