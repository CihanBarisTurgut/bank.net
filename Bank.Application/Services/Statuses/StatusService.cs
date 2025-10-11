using AutoMapper;
using Bank.Application.Contracts.Dtos.Stasuses;
using Bank.Application.Contracts.Services.Statuses;
using Bank.Domain.Entities.Statuses;
using Bank.Domain.Managers.Statuses;
using Bank.Domain.Models.Statuses;

namespace Bank.Application.Services.Statuses;

public class StatusService : IStatusService
{
    private readonly IMapper _objectMapper;
    private readonly StatusManager _statusManager;

    public StatusService(IMapper objectMapper, StatusManager statusManager)
    {
        _objectMapper = objectMapper;
        _statusManager = statusManager;
    }

    public async Task<StatusResponseDto> CreateAsync(StatusCreateDto input)
    {
        var createModel = _objectMapper.Map<StatusCreateDto, StatusCreateModel>(input);
        var status = await _statusManager.CreateAsync(createModel);
        var responseDto = _objectMapper.Map<Status, StatusResponseDto>(status);
        return responseDto;
    }

    public async Task<StatusResponseDto> UpdateAsync(int id, StatusUpdateDto input)
    {
        var updateModel = _objectMapper.Map<StatusUpdateDto, StatusUpdateModel>(input);
        var status = await _statusManager.UpdateAsync(id, updateModel);
        var responseDto = _objectMapper.Map<Status, StatusResponseDto>(status);
        return responseDto;
    }

    public async Task<StatusResponseDto> DeleteAsync(int id)
    {
        var deletedStatus = await _statusManager.DeleteAsync(id);
        var deletedData = _objectMapper.Map<Status, StatusResponseDto>(deletedStatus);
        return deletedData;
    }

    public async Task<StatusResponseDto> GetByIdAsync(int id)
    {
        var status = await _statusManager.GetByIdAsync(id);
        var getData = _objectMapper.Map<Status, StatusResponseDto>(status);
        return getData;
    }

    public async Task<IEnumerable<StatusResponseDto>> GetListAsync()
    {
        var statuses = await _statusManager.GetListAsync(c => true);
        var listedData = _objectMapper.Map<IEnumerable<Status>, IEnumerable<StatusResponseDto>>(statuses);
        return listedData;
    }
}