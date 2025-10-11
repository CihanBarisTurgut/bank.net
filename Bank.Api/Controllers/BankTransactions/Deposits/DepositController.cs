using Bank.Application.Contracts.Dtos.BankTransactions;
using Bank.Application.Contracts.Services.BankTransactions;
using Microsoft.AspNetCore.Mvc;

namespace Bank.Api.Controllers.BankTransactions;

[ApiController]
[Route("api/[controller]/")]
public class DepositController:ControllerBase
{
    private readonly IDepositService _depositService;

    public DepositController(IDepositService depositService)
    {
        _depositService = depositService;
    }

    /// <summary>
    /// Hesaba para yatırır.
    /// </summary>
    [HttpPost]
    public async Task<DepositResponseDto> Deposit([FromBody] DepositCreateDto dto)
    {
        return await _depositService.Deposit(dto);
    }
    
}