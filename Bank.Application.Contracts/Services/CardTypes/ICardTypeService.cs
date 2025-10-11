using Bank.Application.Contracts.Dtos.CardTypes;

namespace Bank.Application.Contracts.Services.CardTypes;

public interface ICardTypeService
{
    Task<CardTypeResponseDto> CreateAsync(CardTypeCreateDto input);
    Task<CardTypeResponseDto> UpdateAsync(int id, CardTypeUpdateDto input);
    Task<CardTypeResponseDto> GetByIdAsync(int id);
    Task<IEnumerable<CardTypeResponseDto>> GetListAsync();
    Task<CardTypeResponseDto> DeleteAsync(int id);
}