using Bank.Application.Contracts.Dtos.TransactionTypes;

namespace Bank.Application.Contracts.Services.TransactionTypes;

public interface ITransactionTypeService
{
    Task<TransactionTypeResponseDto> CreateAsync(TransactionTypeCreateDto input);
    Task<TransactionTypeResponseDto> UpdateAsync(int id, TransactionTypeUpdateDto input);
    Task<TransactionTypeResponseDto> DeleteAsync(int id);
    Task<TransactionTypeResponseDto> GetByIdAsync(int id);

    Task<IEnumerable<TransactionTypeResponseDto>> GetListAsync();
}