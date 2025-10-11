using Bank.Application.Contracts.Dtos.OperationTypes;

namespace Bank.Application.Contracts.Services.OperationTypes;

public interface IOperationTypeService
{
    Task<OperationTypeResponseDto> CreateAsync(OperationTypeCreateDto input);
    Task<OperationTypeResponseDto> UpdateAsync(int id, OperationTypeUpdateDto input);
    Task<OperationTypeResponseDto> GetByIdAsync(int id);
    Task<OperationTypeResponseDto> DeleteAsync(int id);

    Task<IEnumerable<OperationTypeResponseDto>> GetListAsync();
}