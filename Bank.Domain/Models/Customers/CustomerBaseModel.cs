namespace Bank.Domain.Models;

public class CustomerBaseModel
{
    public string Name { get; set; }
    public DateTime BirthDate { get; set; }
    public string BirthPlace { get; set; }
    public decimal RiskLimit { get; set; }
    public int StatusId { get; set; }
    public DateTime? LastModificationTime { get; set; }
    public int LastModifierId { get; set; }
    public DateTime CreationTime { get; set; }
    public int CreatorId { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletionTime { get; set; }
    public int DeleterId { get; set; }
}