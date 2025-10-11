namespace Bank.Application.Contracts.Dtos.BankTransactions.Expenses;

public class ExpenseResponseDto : ExpenseBaseDto
{
    public int? OldBalance { get; set; }
    public int? NewBalance { get; set; }
}