namespace NV_CRM_Service.Aggregates;

/// <summary>
/// Implements the Session for an User
/// </summary>
public class LoginSession
{
    private Guid userId;
    private User.Role role;
    private Guid _id;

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

    public Guid Id
    {
        get
        {
            return _id;
        }
        init
        {
            _id = value;
        }
    }

    public User.Role Role
    {
        get
        {
            return role;
        }
        init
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
        Id = sessionId;
        Role = role;
    }
}