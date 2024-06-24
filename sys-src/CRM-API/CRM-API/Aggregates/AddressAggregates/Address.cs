using System.ComponentModel.DataAnnotations;

namespace CRM_API.Aggregates.AddressAggregates;

public class Address
{
    private Guid id;
    
    private Guid userId;
    
    private ShippingAddress shippingAddress;
    
    private BillingAddress billingAddress;
    
    private DateTime createdAt;

    private DateTime updatedAt;
    
    public Guid Id
    {
        get { return id; }
        init { id = value; }
    }
    
    public Guid UserId
    {
        get { return userId; }
        init { userId = value; }
    }
    
    public ShippingAddress ShippingAddress 
    {
        get
        {
            return shippingAddress;
        }
        set
        {
            shippingAddress = value;
        }
    }
    
    public BillingAddress BillingAddress 
    {
        get
        {
            return billingAddress;
        }
        set
        {
            billingAddress = value;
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
            createdAt = value;
        }
    }
    
    public DateTime UpdatedAt 
    {
        get
        {
            return updatedAt;
        }
        set
        {
            updatedAt = value;
        }
    }
}