using CRM_API.EntityFramework;
using NV_CRM_Service.Aggregates;

namespace NV_CRM_Service.Services;

public class LoginService
{
    public virtual LoginSession Login(List<User> users, string password, Guid sessionId)
    {
        if (users.Count == 0)
        {
            throw new ArgumentException("E-Mail Address does not exist");
        }
        var user = users.First();
        LoginSession session = null;
        if (user.Password == password)
        {
            session = new LoginSession(user.Id, user.UserRole, sessionId);
        }
        else
        {
            throw new ArgumentException("Password is incorrect");
        }
        

        return session;
    }
}