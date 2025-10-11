namespace Bank.Domain.Models.Accounts;

public class AccountBaseModel
{
    public int StatusId { get; set; }
    public string Iban { get; set; }
    public string Name { get; set; }

    public DateTime? LastModificationTime { get; set; }
    public int LastModifierId { get; set; }
    public DateTime CreationTime { get; set; }
    public int CreatorId { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletionTime { get; set; }
    public int DeleterId { get; set; }
}