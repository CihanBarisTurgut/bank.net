namespace Bank.Domain.Common.Auditing;

public interface IHasModificationTime
{
    DateTime? LastModificationTime { get; set; }
}