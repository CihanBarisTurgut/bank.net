using Bank.Application.Contracts.Dtos.BankTransactions.Transfers;
using Bank.Application.Contracts.Services.BankTransactions.Transfers;
using Microsoft.AspNetCore.Mvc;

namespace Bank.Api.Controllers.BankTransactions.Transfers;

[ApiController]
[Route("api/[controller]/")]
public class TransferController : ControllerBase
{
    private readonly ITransferService _transferService;

    public TransferController(ITransferService transferService)
    {
        _transferService = transferService;
    }

    /// <summary>
    /// Iban'lar arası para transferi yapar.
    /// </summary>
    [HttpPost]
    public async Task<TransferResponseDto> Transfer([FromBody] TransferCreateDto dto)
    {
        return await _transferService.Transfer(dto);
    }

}