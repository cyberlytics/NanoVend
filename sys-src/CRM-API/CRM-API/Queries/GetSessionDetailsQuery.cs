namespace CRM_API.Queries;

public class GetSessionDetailsQuery
{
    public Guid sessionId { get; set; }
    
    public GetSessionDetailsQuery(Guid sessionId)
    {
        this.sessionId = sessionId;
    }
}