using Bank.Application.Contracts.Dtos.BankTransactions.Withdraws;
using Bank.Application.Contracts.Services.BankTransactions.Withdraws;
using Microsoft.AspNetCore.Mvc;

namespace Bank.Api.Controllers.BankTransactions.Withdraws;

[ApiController]
[Route("api/[controller]/")]
public class WithdrawController:ControllerBase
{
    private readonly IWithdrawService _withdrawService;

    public WithdrawController(IWithdrawService WithdrawService)
    {
        _withdrawService = WithdrawService;
    }

    /// <summary>
    /// Hesaptan para çeker.
    /// </summary>
    [HttpPost]
    public async Task<WithdrawResponseDto> Withdraw([FromBody] WithdrawCreateDto dto)
    {
        return await _withdrawService.Withdraw(dto);
    }
}