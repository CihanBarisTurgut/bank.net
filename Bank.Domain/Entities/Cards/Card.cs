using Bank.Domain.Common;
using Bank.Domain.Entities.Accounts;
using Bank.Domain.Entities.CardTypes;
using Bank.Domain.Entities.Customers;
using Bank.Domain.Entities.Statuses;
using Bank.Domain.Entities.Transactions;

namespace Bank.Domain.Entities.Cards;

public class Card : FullAuditedEntity<int>
{
    public int CustomerId { get; set; }
    public int? AccountId { get; set; }
    public int CardTypeId { get; set; }
    public int StatusId { get; set; }

    public string CardNumber { get; set; }
    public short ExpiryMonth { get; set; }
    public short ExpiryYear { get; set; }
    public string Cvv { get; set; }
    public decimal? CreditCardLimit { get; set; }
    public decimal? CreditCardCurrentDebt { get; set; }
    public decimal? Balance { get; set; }
    public virtual Status Status { get; set; }
    public virtual Customer Customer { get; set; }
    public virtual Account Account { get; set; }
    public virtual CardType CardType { get; set; }
    public virtual ICollection<Transaction> Transactions { get; set; }

    public Card(int CustomerId, int? AccountId, int CardTypeId, int StatusId, string CardNumber, short expiryMonth,
        short expiryYear
        , string Cvv, decimal? CreditCardLimit, decimal? CreditCardCurrentDebt, decimal? Balance)
    {
        this.CustomerId = CustomerId;
        this.AccountId = AccountId;
        this.CardTypeId = CardTypeId;
        this.StatusId = StatusId;
        this.CardNumber = CardNumber;
        this.ExpiryMonth = expiryMonth;
        this.ExpiryYear = expiryYear;
        this.Cvv = Cvv;
        this.CreditCardLimit = CreditCardLimit;
        this.CreditCardCurrentDebt = CreditCardCurrentDebt;
        this.Balance = Balance;
    }
}