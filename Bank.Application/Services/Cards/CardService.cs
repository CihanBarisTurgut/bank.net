using AutoMapper;
using Bank.Application.Contracts.Dtos.Cards;
using Bank.Application.Contracts.Services.Cards;
using Bank.Domain.Entities.Cards;
using Bank.Domain.Managers.Cards;
using Bank.Domain.Models.Cards;

namespace Bank.Application.Services.Cards;

public class CardService : ICardService
{
    private readonly IMapper _objectMapper;
    private readonly CardManager _cardManager;

    public CardService(
        IMapper objectMapper,
        CardManager cardManager)
    {
        _objectMapper = objectMapper;
        _cardManager = cardManager;
    }

    public async Task<CardResponseDto> CreateAsync(CardCreateDto input)
    {
        var createModel = _objectMapper.Map<CardCreateDto, CardCreateModel>(input);
        var card = await _cardManager.CreateAsync(createModel);
        var responseDto = _objectMapper.Map<Card, CardResponseDto>(card);
        return responseDto;
    }

    public async Task<CardResponseDto> UpdateAsync(int id, CardUpdateDto input)
    {
        var updateModel = _objectMapper.Map<CardUpdateDto, CardUpdateModel>(input);
        var card = await _cardManager.UpdateAsync(id, updateModel);
        var responseDto = _objectMapper.Map<Card, CardResponseDto>(card);
        return responseDto;
    }

    public async Task<CardResponseDto> DeleteAsync(int id)
    {
        var deletedCard = await _cardManager.DeleteAsync(id);
        var deletedData = _objectMapper.Map<Card, CardResponseDto>(deletedCard);
        return deletedData;
    }

    public async Task<IEnumerable<CardResponseDto>> GetListAsync()
    {
        var listedCards = await _cardManager.GetListAsync(c => true);
        var listedData = _objectMapper.Map<IEnumerable<Card>, IEnumerable<CardResponseDto>>(listedCards);
        return listedData;
    }

    public async Task<CardResponseDto> GetByIdAsync(int id)
    {
        var card = await _cardManager.GetByIdAsync(id);
        var getData = _objectMapper.Map<Card, CardResponseDto>(card);
        return getData;
    }
}