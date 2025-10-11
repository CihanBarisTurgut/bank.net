namespace Bank.Application.Contracts.Dtos.Accounts;

public class AccountBaseDto
{
    public int StatusId { get; set; }
    public string Iban { get; set; }
    public string Name { get; set; }
}