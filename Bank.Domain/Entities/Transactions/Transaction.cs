using Bank.Domain.Common;
using Bank.Domain.Entities.Cards;
using Bank.Domain.Entities.TransactionTypes;

namespace Bank.Domain.Entities.Transactions;

public class Transaction : FullAuditedEntity<int>
{
    public int CardId { get; set; }
    public int TransactionTypeId { get; set; }

    public string Description { get; set; }
    public decimal Amount { get; set; }

    public virtual Card Card { get; set; }
    public virtual TransactionType TransactionType { get; set; }
}