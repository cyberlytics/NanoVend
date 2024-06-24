using System.Runtime.InteropServices.JavaScript;
using System.Text.RegularExpressions;

namespace NV_CRM_Service.Aggregates;

public class User
{
    public enum Role
    {
        User,
        Seller,
        Administrator
    }
        

    private Guid id;
    private string firstName;
    private string lastName;
    private string eMailAddress;
    private string password;
    private string phoneNumber;
    private Role role;
    private DateTime createdAt;
    private DateTime modifiedAt;

    public Guid Id
    {
        get
        {
            return id;
        }
        set
        {
            id = value;
        }
    }

    public string FirstName
    {
        get
        {
            return firstName;
        }
        set
        {
            firstName = value;
        }
    }
    
    public string LastName
    {
        get
        {
            return lastName;
        }
        set
        {
            lastName = value;
        }
    }

    public string EMailAddress
    {
        get
        {
            return eMailAddress;
        }
        set
        {
            if (Regex.IsMatch(value, @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$"))
            {
                eMailAddress = value;
            }
            else
            {
                throw new ArgumentException("Invalid E-Mail Address");
            }
        }
    }

    public string Password
    {
        get
        {
            return password;
        }
        set
        {
            password = value;
        }
    }

    public string PhoneNumber
    {
        get
        {
            return phoneNumber;
        }
        set
        {
            phoneNumber = value;
        }
    }

    public Role UserRole
    {
        get
        {
            return role;
        }
        set
        {
            role = value;
        }
    }

    public DateTime CreatedAt
    {
        get
        {
            return createdAt;
        }
        set
        {
            if (createdAt == DateTime.MinValue)
            {
                createdAt = value;
            }
        }
    }

    public DateTime ModifiedAt
    {
        get
        {
            return modifiedAt;
        }

        set
        {
            modifiedAt = value;
        }
    }

    public User()
    {
        CreatedAt = DateTime.Now;
        UserRole = Role.User;
    }
}