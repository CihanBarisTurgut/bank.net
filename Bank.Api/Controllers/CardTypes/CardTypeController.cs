using Bank.Application.Contracts.Dtos.CardTypes;
using Bank.Application.Contracts.Services.CardTypes;
using Microsoft.AspNetCore.Mvc;

namespace Bank.Api.Controllers.CardTypes;

[ApiController]
[Route("api/[controller]")]
public class CardTypeController:ControllerBase
{
        private readonly ICardTypeService _cardTypeService;
 
        public  CardTypeController(ICardTypeService cardTypeService)
     {
         _cardTypeService = cardTypeService;
     }
        
    /// <summary>
    /// Id ile kart tipi listeleme işlemini gerçekleştirir.
    /// </summary>
    [HttpGet("details/{id}")]
    public async Task<CardTypeResponseDto> GetById(int id)
    {
        return await _cardTypeService.GetByIdAsync(id);
    }
    
    
    /// <summary>
    /// Kart tipi ekleme işlemini gerçekleştirir.
    /// </summary>
    [HttpPost]
    public async Task<CardTypeResponseDto> Create([FromBody] CardTypeCreateDto  dto)
    {
        return await _cardTypeService.CreateAsync(dto);
    }

    /// <summary>
    /// Id ile kart tipi güncelleme işlemini gerçekleştirir.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<CardTypeResponseDto> Update(int id, [FromBody] CardTypeUpdateDto dto)
    {
        return await _cardTypeService.UpdateAsync(id,dto);
    }     
        
    /// <summary>
    /// Tüm kart tiplerini listeleme işlemini gerçekleştirir.
    /// </summary>
    [HttpGet]
    public async Task<IEnumerable<CardTypeResponseDto>> GetList()
    {
        return await _cardTypeService.GetListAsync();

    }
    
    /// <summary>
    /// Kart tipi silme(hard delete) işlemini gerçekleştirir.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<CardTypeResponseDto> Delete(int id)
    {
        return await _cardTypeService.DeleteAsync(id);
    }
}