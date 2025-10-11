using AutoMapper;
using Bank.Application.Contracts.Dtos.CardTypes;
using Bank.Domain.Entities.CardTypes;
using Bank.Domain.Models.CardTypes;

namespace Bank.Application.Profiles.CardTypes;

public class CardTypeProfile : Profile
{
    public CardTypeProfile()
    {
        CreateMap<CardType, CardTypeResponseDto>();
        CreateMap<CardTypeCreateDto, CardTypeCreateModel>();

        CreateMap<CardTypeUpdateDto, CardTypeUpdateModel>();
        CreateMap<CardType, CardTypeResponseDto>();
    }
}