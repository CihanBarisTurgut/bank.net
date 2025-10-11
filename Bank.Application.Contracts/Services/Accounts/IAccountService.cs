using Bank.Application.Contracts.Dtos.Accounts;

namespace Bank.Application.Contracts.Services.Accounts;

public interface IAccountService
{
    Task<AccountResponseDto> CreateAsync(AccountCreateDto input);
    Task<AccountResponseDto> UpdateAsync(int id, AccountUpdateDto input);

    Task<AccountResponseDto> DeleteAsync(int id); // Soft delete
    Task<AccountResponseDto> GetByIdAsync(int id);
    Task<IEnumerable<AccountResponseDto>> GetListAsync();
}