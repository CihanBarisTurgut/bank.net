using AutoMapper;
using Bank.Application.Contracts.Dtos.Cards;
using Bank.Domain.Entities.Cards;
using Bank.Domain.Models.Cards;

namespace Bank.Application.Profiles.Cards;

public class CardProfile : Profile
{
    public CardProfile()
    {
        CreateMap<Card, CardResponseDto>();
        CreateMap<CardCreateDto, CardCreateModel>();

        CreateMap<CardUpdateDto, CardUpdateModel>();
        CreateMap<Card, CardResponseDto>();
    }
}