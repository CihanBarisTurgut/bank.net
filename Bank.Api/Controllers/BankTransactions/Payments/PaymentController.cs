using Bank.Application.Contracts.Dtos.BankTransactions.Payments;
using Bank.Application.Contracts.Services.BankTransactions.Payments;
using Microsoft.AspNetCore.Mvc;

namespace Bank.Api.Controllers.BankTransactions.Payments;

[ApiController]
[Route("[controller]")]
public class PaymentController:ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    /// <summary>
    /// Kredi kartı borcunu ibandan öder.
    /// </summary>
    [HttpPost]
    public async Task<PaymentResponseDto> Payment([FromBody] PaymentCreateDto dto)
    {
        return await _paymentService.Payment(dto);
    }
}