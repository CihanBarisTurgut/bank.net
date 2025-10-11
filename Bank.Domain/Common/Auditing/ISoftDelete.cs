namespace Bank.Domain.Common.Auditing;

public interface ISoftDelete
{
    bool IsDeleted { get; set; }
}