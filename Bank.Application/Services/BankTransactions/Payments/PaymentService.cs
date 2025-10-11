using AutoMapper;
using Bank.Application.Contracts.Dtos.BankTransactions.Payments;
using Bank.Application.Contracts.Services.BankTransactions.Payments;
using Bank.Domain.Managers.BankTransactions.Payments;
using Bank.Domain.Models.BankTransactions.Payments;

namespace Bank.Application.Services.BankTransactions.Payments;

public class PaymentService : IPaymentService
{
    private readonly PaymentManager _paymentManager;
    private readonly IMapper _objectMapper;

    public PaymentService(PaymentManager paymentManager, IMapper objectMapper)
    {
        _paymentManager = paymentManager;
        _objectMapper = objectMapper;
    }

    public async Task<PaymentResponseDto> Payment(PaymentCreateDto input)
    {
        var createModel = _objectMapper.Map<PaymentCreateDto, PaymentCreateModel>(input);
        var payment = await _paymentManager.Payment(createModel);
        var responseDto = _objectMapper.Map<PaymentResultModel, PaymentResponseDto>(payment);
        return responseDto;
    }
}