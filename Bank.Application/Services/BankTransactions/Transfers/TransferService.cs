using AutoMapper;
using Bank.Application.Contracts.Dtos.BankTransactions.Transfers;
using Bank.Application.Contracts.Services.BankTransactions.Transfers;
using Bank.Domain.Managers.BankTransactions.Transfers;
using Bank.Domain.Models.BankTransactions.Transfers;

namespace Bank.Application.Services.BankTransactions.Transfers;

public class TransferService : ITransferService
{
    private readonly IMapper _objectMapper;
    private readonly TransferManager _transferManager;

    public TransferService(IMapper objectMapper, TransferManager expenseManager)
    {
        _objectMapper = objectMapper;
        _transferManager = expenseManager;
    }

    public async Task<TransferResponseDto> Transfer(TransferCreateDto input)
    {
        var createModel = _objectMapper.Map<TransferCreateDto, TransferCreateModel>(input);
        var transfer = await _transferManager.Transfer(createModel);
        var responseDto = _objectMapper.Map<TransferResultModel, TransferResponseDto>(transfer);
        return responseDto;
    }
}