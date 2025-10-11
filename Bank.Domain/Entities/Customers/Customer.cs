using Bank.Domain.Common;
using Bank.Domain.Entities.Accounts;
using Bank.Domain.Entities.Cards;
using Bank.Domain.Entities.Statuses;

namespace Bank.Domain.Entities.Customers;

public class Customer : FullAuditedEntity<int>
{
    public int StatusId;

    public string Name { get; set; }
    public string TcNo { get; set; }
    public DateTime BirthDate { get; set; }
    public string BirthPlace { get; set; }
    public decimal RiskLimit { get; set; }
    public virtual Status Status { get; set; }
    public virtual ICollection<Account> Accounts { get; set; }
    public virtual ICollection<Card> Cards { get; set; }


    public Customer(string Name, string TcNo, DateTime BirthDate, string BirthPlace, decimal RiskLimit, int StatusId)
    {
        this.Name = Name;
        this.TcNo = TcNo;
        this.BirthDate = BirthDate;
        this.BirthPlace = BirthPlace;
        this.RiskLimit = RiskLimit;
        this.StatusId = StatusId;
    }
}