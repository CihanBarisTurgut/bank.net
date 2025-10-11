namespace Bank.Domain.Common.Auditing;

public interface IHasCreationTime
{
    DateTime CreationTime { get; set; }
}