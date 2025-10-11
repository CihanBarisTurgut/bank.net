namespace Bank.Application.Contracts.Dtos.Accounts;

public class AccountResponseDto : AccountBaseDto
{
    public int Id { get; set; }
    public bool IsDeleted { get; set; }
}