using Bank.Application.Contracts.Dtos.Stasuses;
using Bank.Application.Contracts.Services.Statuses;
using Microsoft.AspNetCore.Mvc;

namespace Bank.Api.Controllers.Statuses;


[ApiController]
[Route("api/[controller]")]
public class StatusController:ControllerBase
{
    private readonly IStatusService _statusService;

    public StatusController(IStatusService statusService)
    {
        _statusService = statusService;
    }
    
    /// <summary>
    /// Id ile işlem tipi listeleme işlemini gerçekleştirir.
    /// </summary>
    [HttpGet("details/{id}")]
    public async Task<StatusResponseDto> GetById(int id)
    {
        return await _statusService.GetByIdAsync(id);
    }
    
    
    /// <summary>
    /// Durum ekleme işlemini gerçekleştirir.
    /// </summary>
    [HttpPost]
    public async Task<StatusResponseDto> Create([FromBody] StatusCreateDto  dto)
    {
        return await _statusService.CreateAsync(dto);
    }

    /// <summary>
    /// Id ile durum güncelleme işlemini gerçekleştirir.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<StatusResponseDto> Update(int id, [FromBody] StatusUpdateDto dto)
    {
        return await _statusService.UpdateAsync(id,dto);
    }

    /// <summary>
    /// Id ile durum silme(hard delete) işlemini gerçekleştirir.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<StatusResponseDto> Delete(int id)
    {
        return await _statusService.DeleteAsync(id);
    }
    
    /// <summary>
    /// Tüm durum listeleme işlemini gerçekleştirir.
    /// </summary>
    [HttpGet]
    public async Task<IEnumerable<StatusResponseDto>> GetList()
    {
        return await _statusService.GetListAsync();
    }
}