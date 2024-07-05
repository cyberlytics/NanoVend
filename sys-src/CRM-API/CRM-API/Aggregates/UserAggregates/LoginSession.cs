namespace CRM_API.Aggregates.UserAggregates;

/// <summary>
/// Implements the Session for an User
/// </summary>
public class LoginSession
{
    private Guid _userId;
    private User.Role _role;

    /// <summary>
    /// User Id
    /// </summary>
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

    /// <summary>
    /// Session Id
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Role of the User
    /// </summary>
    public User.Role Role
    {
        get
        {
            return _role;
        }
        init
        {
            _role = value;
        }
    }
    
    /// <summary>
    /// Default constructor
    /// </summary>
    public LoginSession()
    {
    }

    /// <summary>
    /// Constructor for the LoginSession
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="role"></param>
    /// <param name="sessionId"></param>
    public LoginSession(Guid userId,User.Role role,Guid sessionId)
    {
        UserId = userId;
        Id = sessionId;
        Role = role;
    }
}