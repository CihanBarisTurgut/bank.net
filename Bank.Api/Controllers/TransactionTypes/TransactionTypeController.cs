using Bank.Application.Contracts.Dtos.TransactionTypes;
using Bank.Application.Contracts.Services.TransactionTypes;
using Microsoft.AspNetCore.Mvc;

namespace Bank.Api.Controllers.TransactionTypes;

[ApiController]
[Route("[controller]")]
public class TransactionTypeController:ControllerBase
{
    private readonly ITransactionTypeService _transactionTypeService;

    public TransactionTypeController(ITransactionTypeService transactionTypeService)
    {
        _transactionTypeService = transactionTypeService;
    }
    
    /// <summary>
    /// Id ile işlem tipi listeleme işlemini gerçekleştirir.
    /// </summary>
    [HttpGet("details/{id}")]
    public async Task<TransactionTypeResponseDto> GetById(int id)
    {
        return await _transactionTypeService.GetByIdAsync(id);
    }
    
    /// <summary>
    /// İşlem tipi ekleme işlemini gerçekleştirir.
    /// </summary>
    [HttpPost]
    public async Task<TransactionTypeResponseDto> Create([FromBody] TransactionTypeCreateDto  dto)
    {
        return await _transactionTypeService.CreateAsync(dto);
    }

    /// <summary>
    /// Id ile işlem tipi güncelleme işlemini gerçekleştirir.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<TransactionTypeResponseDto> Update(int id, [FromBody] TransactionTypeUpdateDto dto)
    {
        return await _transactionTypeService.UpdateAsync(id,dto);
    }

    /// <summary>
    /// Id ile işlem tipi silme(hard delete) işlemini gerçekleştirir.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<TransactionTypeResponseDto> Delete(int id)
    {
        return await _transactionTypeService.DeleteAsync(id);
    }
    
    /// <summary>
    /// Tüm işlem tiplerini listeleme işlemini gerçekleştirir.
    /// </summary>
    [HttpGet]
    public async Task<IEnumerable<TransactionTypeResponseDto>> GetList()
    {
      return await _transactionTypeService.GetListAsync();
    }
    
    
}