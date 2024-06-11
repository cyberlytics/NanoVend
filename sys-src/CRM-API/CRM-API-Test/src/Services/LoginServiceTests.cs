using NV_CRM_Service.Aggregates;
using NV_CRM_Service.Services;

namespace CRM_API_Test.Services;

public class LoginServiceTests
{
    public static readonly TheoryData<
        List<User>, // users
        string, //password
        Guid, //sessionId
        LoginSession //expected
    > LoginData = new()
    {
        {
            new List<User>(), // users
            "password", // password
            Guid.NewGuid(), // sessionId
            null // expected
        },
        {
            new List<User>
            {
                new User { Id = Guid.Parse("12acf55c-343d-4261-9da8-412c87e04fa3"), Password = "password", UserRole = User.Role.User }
            }, // users
            "password", // password
            Guid.Parse("f5b54afd-c747-4cf5-b26d-afd37f88209d"), // sessionId
            new LoginSession(Guid.Parse("12acf55c-343d-4261-9da8-412c87e04fa3"), User.Role.User, Guid.Parse("f5b54afd-c747-4cf5-b26d-afd37f88209d")) // expected
        }
    };
        
    [Theory]
    [MemberData(nameof(LoginData))]
    public void TestLoginService(List<User> users, string password, Guid sessionId, LoginSession expected)
    {
        // Arrange
        var loginService = new LoginService();
        
        // Act
        try{
            var result = loginService.login(users, password, sessionId);
            Assert.Equal(expected.UserId,result.UserId);
            Assert.Equal(expected.SessionId,result.SessionId);
            Assert.Equal(expected.Role,result.Role);
            
        } catch (ArgumentException ex) {
            Assert.Equal("E-Mail Address does not exist", ex.Message);
        }
    }
}