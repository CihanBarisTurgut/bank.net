using Bank.Domain.Common;
using Bank.Domain.Common.Auditing;
using Bank.Domain.Entities.Accounts;
using Bank.Domain.Entities.Cards;
using Bank.Domain.Entities.Customers;

namespace Bank.Domain.Entities.Statuses;

public class Status : AuditedEntity<int>,ICreationAuditedObject<int>
{
    public string Name { get; set; }               
    public int CreatorId { get; set; } 
    public DateTime CreationTime {get; set;}
    public virtual ICollection<Customer> Customers { get; set; }  // bir statusun birden fazla müşterisi olur
    public virtual ICollection <Account> Accounts { get; set; }   // bir statusun birden fazla hesabı olur
    public virtual ICollection <Card> Cards { get; set; }         // bir statusun birden fazla cardı olur
    
    public Status(string name)
    {
        Name = name;
    }
    public Status()
    {
    }
}
