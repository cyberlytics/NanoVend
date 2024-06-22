namespace NV_CRM_Service.Aggregates;

/// <summary>
/// Implements the Session for an User
/// </summary>
public class LoginSession
{
    private Guid _userId;
    private User.Role _role;
    private Guid _id;

    public Guid UserId
    {
        get
        {
            return _userId;
        }
        set
        {
            if (_userId == Guid.Empty)
            {
                _userId = value;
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
            return _role;
        }
        init
        {
            if (_role == null)
            {
                _role = value;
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