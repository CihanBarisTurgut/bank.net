using AutoMapper;
using Bank.Application.Contracts.Dtos.OperationTypes;
using Bank.Application.Contracts.Services.OperationTypes;
using Bank.Domain.Entities.OperationTypes;
using Bank.Domain.Managers.OperationTypes;
using Bank.Domain.Models.OperationTypes;

namespace Bank.Application.Services.OperationTypes;

public class OperationTypeService : IOperationTypeService
{
    private readonly IMapper _objectMapper;
    private readonly OperationTypeManager _operationTypeManager;

    public OperationTypeService(IMapper objectMapper, OperationTypeManager operationTypeManager)
    {
        _objectMapper = objectMapper;
        _operationTypeManager = operationTypeManager;
    }

    public async Task<OperationTypeResponseDto> CreateAsync(OperationTypeCreateDto input)
    {
        var createModel = _objectMapper.Map<OperationTypeCreateDto, OperationTypeCreateModel>(input);
        var operationType = await _operationTypeManager.CreateAsync(createModel);
        var responseDto = _objectMapper.Map<OperationType, OperationTypeResponseDto>(operationType);
        return responseDto;
    }

    public async Task<OperationTypeResponseDto> UpdateAsync(int id, OperationTypeUpdateDto input)
    {
        var updateModel = _objectMapper.Map<OperationTypeUpdateDto, OperationTypeUpdateModel>(input);
        var operationType = await _operationTypeManager.UpdateAsync(id, updateModel);
        var responseDto = _objectMapper.Map<OperationType, OperationTypeResponseDto>(operationType);
        return responseDto;
    }

    public async Task<OperationTypeResponseDto> DeleteAsync(int id)
    {
        var deletedOperationType = await _operationTypeManager.DeleteAsync(id);
        var deletedData = _objectMapper.Map<OperationType, OperationTypeResponseDto>(deletedOperationType);
        return deletedData;
    }

    public async Task<OperationTypeResponseDto> GetByIdAsync(int id)
    {
        var card = await _operationTypeManager.GetByIdAsync(id);
        var getData = _objectMapper.Map<OperationType, OperationTypeResponseDto>(card);
        return getData;
    }

    public async Task<IEnumerable<OperationTypeResponseDto>> GetListAsync()
    {
        var listedOperationTypes = await _operationTypeManager.GetListAsync(c => true);
        var listedData =
            _objectMapper.Map<IEnumerable<OperationType>, IEnumerable<OperationTypeResponseDto>>(listedOperationTypes);
        return listedData;
    }
}