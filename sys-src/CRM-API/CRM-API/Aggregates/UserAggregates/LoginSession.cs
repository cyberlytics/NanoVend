namespace NV_CRM_Service.Aggregates;

/// <summary>
/// Implements the Session for an User
/// </summary>
public class LoginSession
{
    private Guid userId;
    private User.Role role;
    private Guid sessionId;

    public Guid UserId
    {
        get
        {
            return userId;
        }
        set
        {
            if (userId == null || userId == Guid.Empty)
            {
                userId = value;
            }
        }
    }

    public Guid SessionId
    {
        get
        {
            return sessionId;
        }
        set
        {
            if (sessionId == null || sessionId == Guid.Empty)
            {
                sessionId = value;
            }
        }
    }

    public User.Role Role
    {
        get
        {
            return role;
        }
        set
        {
            if (role == null)
            {
                role = value;
            }
        }
    }
    
    public LoginSession()
    {
    }
    public LoginSession(Guid userId,User.Role role,Guid sessionId)
    {
        UserId = userId;
        SessionId = sessionId;
        Role = role;
    }
}