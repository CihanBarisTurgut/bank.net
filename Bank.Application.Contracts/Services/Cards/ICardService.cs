using Bank.Application.Contracts.Dtos.Cards;

namespace Bank.Application.Contracts.Services.Cards;

public interface ICardService
{
    Task<CardResponseDto> CreateAsync(CardCreateDto input);
    Task<CardResponseDto> UpdateAsync(int id, CardUpdateDto input);

    Task<CardResponseDto> DeleteAsync(int id); // Soft delete
    Task<CardResponseDto> GetByIdAsync(int id);
    Task<IEnumerable<CardResponseDto>> GetListAsync();
}