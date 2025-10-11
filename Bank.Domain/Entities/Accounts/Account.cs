using Bank.Domain.Common;
using Bank.Domain.Entities.Cards;
using Bank.Domain.Entities.Customers;
using Bank.Domain.Entities.Statuses;

namespace Bank.Domain.Entities.Accounts;

public class Account : FullAuditedEntity<int>
{
    public int CustomerId { get; set; }
    public int StatusId { get; set; }
    public string Iban { get; set; }
    public string Name { get; set; }
    public virtual Status Status { get; set; }
    public virtual Customer Customer { get; set; }
    public virtual ICollection<Card> Cards { get; set; }

    public Account(int CustomerId, int StatusId, string Iban, string Name)
    {
        this.CustomerId = CustomerId;
        this.StatusId = StatusId;
        this.Iban = Iban;
        this.Name = Name;
    }
}