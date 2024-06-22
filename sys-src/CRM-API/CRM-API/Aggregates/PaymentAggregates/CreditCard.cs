namespace CRM_API.Aggregates.PaymentAggregates;

/// <summary>
/// Credit Card class
/// </summary>
public class CreditCard
{
    private string _cardType = null!;
    
    private string _cardNumber = null!;
    
    private string _cardHolderName = null!;

    private DateTime _createdAt;

    private DateTime _modifiedAt;
    
    /// <summary>
    /// Credit Card Id
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// User Id
    /// </summary>
    public Guid UserId { get; init; }

    /// <summary>
    /// Type of the card
    /// </summary>
    public string CardType 
    {
        get
        {
            return _cardType;
        }
        set
        {
            _cardType = value;
        }
    }
    
    /// <summary>
    /// Card Number
    /// </summary>
    public string CardNumber 
    {
        get
        {
            return _cardNumber;
        }
        set //TODO: validation
        {
            _cardNumber = value;
        }
    }
    
    /// <summary>
    /// Card Holder Name
    /// </summary>
    public string CardHolderName 
    {
        get
        {
            return _cardHolderName;
        }
        set
        {
            _cardHolderName = value;
        }
    }
    
    /// <summary>
    /// Expiration Date of the card
    /// </summary>
    public string ExpirationDate { get; set; } = null!;

    /// <summary>
    /// Card Verification Code
    /// </summary>
    public string Cvc { get; set; } = null!;

    /// <summary>
    /// Constructor for the CreditCard
    /// </summary>
    public CreditCard()
    {
        _createdAt = DateTime.Now;
    }
}