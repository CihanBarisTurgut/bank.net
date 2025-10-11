using AutoMapper;
using Bank.Application.Contracts.Dtos.BankTransactions.Withdraws;
using Bank.Application.Contracts.Services.BankTransactions.Withdraws;
using Bank.Domain.Managers.BankTransactions.Withdraws;
using Bank.Domain.Models.BankTransactions.Withdraws;

namespace Bank.Application.Services.BankTransactions.Withdraws;

public class WithdrawService : IWithdrawService

{
    private readonly IMapper _objectMapper;
    private readonly WithdrawManager _withdrawManager;

    public WithdrawService(IMapper objectMapper, WithdrawManager withdrawManager)
    {
        _objectMapper = objectMapper;
        _withdrawManager = withdrawManager;
    }

    public async Task<WithdrawResponseDto> Withdraw(WithdrawCreateDto input)
    {
        var createModel = _objectMapper.Map<WithdrawCreateDto, WithdrawCreateModel>(input);
        var withdraw = await _withdrawManager.Withdraw(createModel);
        var responseDto = _objectMapper.Map<WithdrawResultModel, WithdrawResponseDto>(withdraw);
        return responseDto;
    }
}