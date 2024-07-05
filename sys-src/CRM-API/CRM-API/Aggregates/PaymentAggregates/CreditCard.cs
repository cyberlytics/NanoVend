namespace CRM_API.Aggregates.PaymentAggregates;

/// <summary>
/// Credit Card class
/// </summary>
public class CreditCard
{
    private DateTime _createdAt;

    /// <summary>
    /// Modified At
    /// </summary>
    public DateTime? _modifiedAt;


    /// <summary>
    /// Default constructor
    /// </summary>
    /// <param name="id"></param>
    /// <param name="userId"></param>
    /// <param name="cardType"></param>
    /// <param name="cardNumber"></param>
    /// <param name="cardHolderName"></param>
    /// <param name="expirationDate"></param>
    /// <param name="cvc"></param>
    public CreditCard(Guid id, Guid userId, string cardType, string cardNumber, string cardHolderName, string expirationDate, string cvc)
    {
        _createdAt = DateTime.Now;
        _modifiedAt = null;
        Id = id;
        UserId = userId;
        CardType = cardType;
        CardNumber = cardNumber;
        CardHolderName = cardHolderName;
        ExpirationDate = expirationDate;
        Cvc = cvc;
    }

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
    public string CardType { get; set; }

    /// <summary>
    /// Card Number
    /// </summary>
    public string CardNumber
    {
        get;
        set
        ;
    }

    /// <summary>
    /// Card Holder Name
    /// </summary>
    public string CardHolderName { get; set; }

    /// <summary>
    /// Expiration Date of the card
    /// </summary>
    public string ExpirationDate { get; set; }

    /// <summary>
    /// Card Verification Code
    /// </summary>
    public string Cvc { get; set; }
}