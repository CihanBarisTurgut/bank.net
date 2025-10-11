using AutoMapper;
using Bank.Application.Contracts.Dtos.Stasuses;
using Bank.Domain.Entities.Statuses;
using Bank.Domain.Models.Statuses;

namespace Bank.Application.Profiles.Statuses;

public class StatusProfile : Profile
{
    public StatusProfile()
    {
        CreateMap<Status, StatusResponseDto>();
        CreateMap<StatusCreateDto, StatusCreateModel>();

        CreateMap<StatusUpdateDto, StatusUpdateModel>();
        CreateMap<Status, StatusResponseDto>();
    }
}