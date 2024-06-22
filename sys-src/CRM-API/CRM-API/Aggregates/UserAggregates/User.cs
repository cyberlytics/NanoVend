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
        

    private Guid _id;
    private string _firstName;
    private string _lastName;
    private string _eMailAddress;
    private string _password;
    private string _phoneNumber;
    private Role _role;
    private DateTime _createdAt;
    private DateTime _modifiedAt;

    public Guid Id
    {
        get
        {
            return _id;
        }
        set
        {
            _id = value;
        }
    }

    public string FirstName
    {
        get
        {
            return _firstName;
        }
        set
        {
            _firstName = value;
        }
    }
    
    public string LastName
    {
        get
        {
            return _lastName;
        }
        set
        {
            _lastName = value;
        }
    }

    public string EMailAddress
    {
        get
        {
            return _eMailAddress;
        }
        set
        {
            if (Regex.IsMatch(value, @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$"))
            {
                _eMailAddress = value;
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
            return _password;
        }
        set
        {
            _password = value;
        }
    }

    public string PhoneNumber
    {
        get
        {
            return _phoneNumber;
        }
        set
        {
            _phoneNumber = value;
        }
    }

    public Role UserRole
    {
        get
        {
            return _role;
        }
        set
        {
            _role = value;
        }
    }

    public DateTime CreatedAt
    {
        get
        {
            return _createdAt;
        }
        set
        {
            if (_createdAt == DateTime.MinValue)
            {
                _createdAt = value;
            }
        }
    }

    public DateTime ModifiedAt
    {
        get
        {
            return _modifiedAt;
        }

        set
        {
            _modifiedAt = value;
        }
    }

    public User()
    {
        CreatedAt = DateTime.Now;
        UserRole = Role.User;
    }
}