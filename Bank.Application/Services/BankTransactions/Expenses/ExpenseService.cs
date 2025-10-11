using AutoMapper;
using Bank.Application.Contracts.Dtos.BankTransactions.Expenses;
using Bank.Application.Contracts.Dtos.BankTransactions.Withdraws;
using Bank.Application.Contracts.Services.BankTransactions.Expenses;
using Bank.Domain.Managers.BankTransactions.Expenses;
using Bank.Domain.Models;
using Bank.Domain.Models.BankTransactions.Expenses;

namespace Bank.Application.Services.BankTransactions.Expenses;

public class ExpenseService:IExpenseService
{

    private readonly IMapper _objectMapper;
    private readonly ExpenseManager _expenseManager;

    public ExpenseService(IMapper objectMapper, ExpenseManager expenseManager)
    {
        _objectMapper = objectMapper;
        _expenseManager = expenseManager;
    }

    public async Task<ExpenseResponseDto> Expense(ExpenseCreateDto input)
    {
        var createModel=_objectMapper.Map<ExpenseCreateDto,ExpenseCreateModel>(input);
        var withdraw = await _expenseManager.Expense(createModel);
        var responseDto = _objectMapper.Map<ExpenseResultModel, ExpenseResponseDto>(withdraw);
        return responseDto;
    }
}