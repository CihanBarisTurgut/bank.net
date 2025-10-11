using AutoMapper;
using Bank.Application.Contracts.Dtos.AuditLogs;
using Bank.Domain.Entities.AuditLogs;

namespace Bank.Application.Profiles.AuditLogs;

public class AuditLogProfile : Profile
{
    public AuditLogProfile()
    {
        CreateMap<AuditLog, AuditLogResponseDto>();
    }
}