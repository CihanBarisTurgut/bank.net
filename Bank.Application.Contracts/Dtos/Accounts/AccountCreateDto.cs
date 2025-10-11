namespace Bank.Application.Contracts.Dtos.Accounts;

public class AccountCreateDto : AccountBaseDto
{
    public int CustomerId { get; set; }
}