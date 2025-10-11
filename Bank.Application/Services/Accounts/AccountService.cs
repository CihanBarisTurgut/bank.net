using AutoMapper;
using Bank.Application.Contracts.Dtos.Accounts;
using Bank.Application.Contracts.Services.Accounts;
using Bank.Domain.Entities.Accounts;
using Bank.Domain.Managers.Accounts;
using Bank.Domain.Models.Accounts;

namespace Bank.Application.Services.Accounts;

public class AccountService : IAccountService
{
    private readonly IMapper _objectMapper;
    private readonly AccountManager _accountManager;

    public AccountService(
        IMapper objectMapper,
        AccountManager accountManager)
    {
        _objectMapper = objectMapper;
        _accountManager = accountManager;
    }

    public async Task<AccountResponseDto> CreateAsync(AccountCreateDto input)
    {
        var createModel = _objectMapper.Map<AccountCreateDto, AccountCreateModel>(input);
        var account = await _accountManager.CreateAsync(createModel);
        var responseDto = _objectMapper.Map<Account, AccountResponseDto>(account);
        return responseDto;
    }

    public async Task<AccountResponseDto> UpdateAsync(int id, AccountUpdateDto input)
    {
        var updateModel = _objectMapper.Map<AccountUpdateDto, AccountUpdateModel>(input);
        var account = await _accountManager.UpdateAsync(id, updateModel);
        var responseDto = _objectMapper.Map<Account, AccountResponseDto>(account);
        return responseDto;
    }

    public async Task<AccountResponseDto> DeleteAsync(int id)
    {
        var deletedAccount = await _accountManager.DeleteAsync(id);
        var deletedData = _objectMapper.Map<Account, AccountResponseDto>(deletedAccount);
        return deletedData;
    }

    public async Task<IEnumerable<AccountResponseDto>> GetListAsync()
    {
        var listedAccounts = await _accountManager.GetListAsync(c => true);
        var listedData = _objectMapper.Map<IEnumerable<Account>, IEnumerable<AccountResponseDto>>(listedAccounts);
        return listedData;
    }

    public async Task<AccountResponseDto> GetByIdAsync(int id)
    {
        var account = await _accountManager.GetByIdAsync(id);
        var getData = _objectMapper.Map<Account, AccountResponseDto>(account);
        return getData;
    }
}