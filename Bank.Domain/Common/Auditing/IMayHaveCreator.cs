namespace Bank.Domain.Common.Auditing;

public interface IMayHaveCreator<TUserId>
{
    TUserId? CreatorId { get; set; }
}