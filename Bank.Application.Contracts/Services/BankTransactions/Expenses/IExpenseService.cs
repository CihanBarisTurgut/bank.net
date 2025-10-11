using Bank.Application.Contracts.Dtos.BankTransactions.Expenses;


namespace Bank.Application.Contracts.Services.BankTransactions.Expenses;

public interface IExpenseService
{
    Task<ExpenseResponseDto> Expense(ExpenseCreateDto input);
}