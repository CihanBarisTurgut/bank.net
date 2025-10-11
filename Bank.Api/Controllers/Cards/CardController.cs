using Bank.Application.Contracts.Dtos.Cards;
using Bank.Application.Contracts.Services.Cards;
using Microsoft.AspNetCore.Mvc;

namespace Bank.Api.Controllers.Cards;


[ApiController]
[Route("api/[controller]")]
public class CardController:ControllerBase
{
    private readonly ICardService _cardService;

    public CardController(ICardService cardService)
    {
        _cardService = cardService;
    }
    
    /// <summary>
    /// Kart ekleme işlemini gerçekleştirir.
    /// Kredi kartı(id:2) eklerken, account_id null girilir.
    /// Hesap kartı(id:) eklerken, account_id'ye değer girilir.
    /// </summary>
    [HttpPost]
    public async Task<CardResponseDto> Create([FromBody] CardCreateDto  dto)
    {
        return await _cardService.CreateAsync(dto);
        
    }

    /// <summary>
    /// Id ile kart güncelleme işlemini gerçekleştirir.
    /// Hesap kartı için kredi kartı alanlarını null yapınız.
    /// Balance hesap kartında bakiye, kredi kartında kullanılabilir limit olarak tanımlanmaktadır.
    /// Bu sebeple kredi kartında balance'a değer girmeyiniz.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<CardResponseDto> Update(int id, [FromBody] CardUpdateDto dto)
    {
        return await _cardService.UpdateAsync(id,dto);
    }
    
    /// <summary>
    /// Id ile kart silme işlemini gerçekleştirir.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<CardResponseDto> Delete(int id)
    {
        return await _cardService.DeleteAsync(id);
    }
    
    /// <summary>
    /// Tüm kartları listeleme işlemini gerçekleştirir.
    /// </summary>
    [HttpGet]
    public async Task<IEnumerable<CardResponseDto>> GetList()
    {
        return await _cardService.GetListAsync();
    }

    /// <summary>
    /// Id ile müşteri listeleme işlemini gerçekleştirir.
    /// </summary>
    [HttpGet("details/{id}")]
    public async Task<CardResponseDto> GetById(int id)
    {
        return await _cardService.GetByIdAsync(id);
    }
}