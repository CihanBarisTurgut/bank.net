using AutoMapper;
using Bank.Application.Contracts.Dtos.TransactionTypes;
using Bank.Domain.Entities.TransactionTypes;
using Bank.Domain.Models.TransactionTypes;

namespace Bank.Application.Profiles.TransactionTypes;

public class TransactionTypeProfile : Profile
{
    public TransactionTypeProfile()
    {
        CreateMap<TransactionType, TransactionTypeResponseDto>();
        CreateMap<TransactionTypeCreateDto, TransactionTypeCreateModel>();

        CreateMap<TransactionTypeUpdateDto, TransactionTypeUpdateModel>();
        CreateMap<TransactionType, TransactionTypeResponseDto>();
    }
}