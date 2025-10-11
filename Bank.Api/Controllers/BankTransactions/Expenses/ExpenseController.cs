using Bank.Application.Contracts.Dtos.BankTransactions.Expenses;
using Bank.Application.Contracts.Services.BankTransactions.Expenses;
using Microsoft.AspNetCore.Mvc;

namespace Bank.Api.Controllers.BankTransactions.Expenses;

[ApiController]
[Route("api/[controller]/")]
public class ExpenseController:ControllerBase
{
    private readonly IExpenseService _expenseService;

    public ExpenseController(IExpenseService expenseService)
    {
        _expenseService = expenseService;
    }

    /// <summary>
    /// Hesap veya kredi kartından harcama yapar.
    /// </summary>
    [HttpPost]
    public async Task<ExpenseResponseDto> Expense([FromBody] ExpenseCreateDto dto)
    {
        return await _expenseService.Expense(dto);
    }
    
}