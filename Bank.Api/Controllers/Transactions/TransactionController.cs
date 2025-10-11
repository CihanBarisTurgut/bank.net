using Bank.Application.Contracts.Dtos.Transactions;
using Bank.Application.Contracts.Services.Transactions;
using Microsoft.AspNetCore.Mvc;

namespace Bank.Api.Controllers.Transactions;


[ApiController]
[Route("[controller]")]
public class TransactionController:ControllerBase
{
    private readonly ITransactionService _transactionService;

    public TransactionController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }
    
    /// <summary>
    /// Tüm işlemleri listeleme işlemini gerçekleştirir.
    /// </summary>
    [HttpGet]
    public async Task<IEnumerable<TransactionResponseDto>> GetList()
    {
        return await _transactionService.GetListAsync();
    }
}