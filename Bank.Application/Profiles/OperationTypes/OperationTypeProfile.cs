using AutoMapper;
using Bank.Application.Contracts.Dtos.OperationTypes;
using Bank.Domain.Entities.OperationTypes;
using Bank.Domain.Models.OperationTypes;

namespace Bank.Application.Profiles.OperationTypes;

public class OperationTypeProfile : Profile
{
    public OperationTypeProfile()
    {
        CreateMap<OperationType, OperationTypeResponseDto>();
        CreateMap<OperationTypeCreateDto, OperationTypeCreateModel>();

        CreateMap<OperationTypeUpdateDto, OperationTypeUpdateModel>();
        CreateMap<OperationType, OperationTypeResponseDto>();
    }
}