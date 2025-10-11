using Bank.Application.Contracts.Dtos.OperationTypes;
using Bank.Application.Contracts.Services.OperationTypes;
using Microsoft.AspNetCore.Mvc;

namespace Bank.Api.Controllers.OperationTypes;

[ApiController]
[Route("api/[controller]")]
public class OperationTypeController:ControllerBase
{
    private readonly  IOperationTypeService _operationTypeService;

    public OperationTypeController(IOperationTypeService operationTypeService)
    {
        _operationTypeService = operationTypeService;
        
    }

    /// <summary>
    /// Id ile operasyon tipi listeleme işlemini gerçekleştirir.
    /// </summary>
    [HttpGet("details/{id}")]
    public async Task<OperationTypeResponseDto> GetById(int id)
    {
       return await _operationTypeService.GetByIdAsync(id);
    }
    
    
    /// <summary>
    /// Operasyon tipi ekleme işlemini gerçekleştirir.
    /// </summary>
    [HttpPost]
    public async Task<OperationTypeResponseDto> Create([FromBody] OperationTypeCreateDto  dto)
    {
       return await _operationTypeService.CreateAsync(dto);
    }

    /// <summary>
    /// Id ile operasyon tipi güncelleme işlemini gerçekleştirir.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<OperationTypeResponseDto> Update(int id, [FromBody] OperationTypeUpdateDto dto)
    {
       return await _operationTypeService.UpdateAsync(id,dto);
    }

    /// <summary>
    /// Id ile operasyon tipi silme(hard delete) işlemini gerçekleştirir.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<OperationTypeResponseDto> Delete(int id)
    {
        return await _operationTypeService.DeleteAsync(id);
    }
    
    /// <summary>
    /// Tüm operasyon tiplerini listeleme işlemini gerçekleştirir.
    /// </summary>
    [HttpGet]
    public async Task<IEnumerable<OperationTypeResponseDto>> GetList()
    {
       return await _operationTypeService.GetListAsync();
       
    }
}