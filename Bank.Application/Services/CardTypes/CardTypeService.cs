using AutoMapper;
using Bank.Application.Contracts.Dtos.CardTypes;
using Bank.Application.Contracts.Services.CardTypes;
using Bank.Domain.Entities.CardTypes;
using Bank.Domain.Managers.CardTypes;
using Bank.Domain.Models.CardTypes;

namespace Bank.Application.Services.CardTypes;

public class CardTypeService : ICardTypeService
{
    private readonly IMapper _objectMapper;
    private readonly CardTypeManager _cardTypeManager;

    public CardTypeService(IMapper objectMapper, CardTypeManager cardTypeManager)
    {
        _objectMapper = objectMapper;
        _cardTypeManager = cardTypeManager;
    }


    public async Task<CardTypeResponseDto> CreateAsync(CardTypeCreateDto input)
    {
        var createModel = _objectMapper.Map<CardTypeCreateDto, CardTypeCreateModel>(input);
        var cardType = await _cardTypeManager.CreateAsync(createModel);
        var responseDto = _objectMapper.Map<CardType, CardTypeResponseDto>(cardType);
        return responseDto;
    }

    public async Task<CardTypeResponseDto> UpdateAsync(int id, CardTypeUpdateDto input)
    {
        var updateModel = _objectMapper.Map<CardTypeUpdateDto, CardTypeUpdateModel>(input);
        var cardType = await _cardTypeManager.UpdateAsync(id, updateModel);
        var responseDto = _objectMapper.Map<CardType, CardTypeResponseDto>(cardType);
        return responseDto;
    }

    public async Task<CardTypeResponseDto> DeleteAsync(int id)
    {
        var deletedCardType = await _cardTypeManager.DeleteAsync(id);
        var deletedData = _objectMapper.Map<CardType, CardTypeResponseDto>(deletedCardType);
        return deletedData;
    }

    public async Task<CardTypeResponseDto> GetByIdAsync(int id)
    {
        var card = await _cardTypeManager.GetByIdAsync(id);
        var getData = _objectMapper.Map<CardType, CardTypeResponseDto>(card);
        return getData;
    }

    public async Task<IEnumerable<CardTypeResponseDto>> GetListAsync()
    {
        var listedCardTypes = await _cardTypeManager.GetListAsync(c => true);
        var listedData = _objectMapper.Map<IEnumerable<CardType>, IEnumerable<CardTypeResponseDto>>(listedCardTypes);
        return listedData;
    }
}