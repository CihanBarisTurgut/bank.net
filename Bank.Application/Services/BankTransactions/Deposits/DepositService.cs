using AutoMapper;
using Bank.Application.Contracts.Dtos.BankTransactions;
using Bank.Application.Contracts.Services.BankTransactions;
using Bank.Domain.Managers.BankTransactions.Deposits;
using Bank.Domain.Models.BankTransactions;

namespace Bank.Application.Services.BankTransactions;

public class DepositService : IDepositService
{
    private readonly IMapper _objectMapper;
    private readonly DepositManager _depositManager;

    public DepositService(IMapper ObjectMapper, DepositManager depositManager)
    {
        _objectMapper = ObjectMapper;
        _depositManager = depositManager;
    }

    public async Task<DepositResponseDto> Deposit(DepositCreateDto input)
    {
        var createModel = _objectMapper.Map<DepositCreateDto, DepositCreateModel>(input);
        var deposit = await _depositManager.Deposit(createModel);
        var responseDto = _objectMapper.Map<DepositResultModel, DepositResponseDto>(deposit);
        return responseDto;
    }
}