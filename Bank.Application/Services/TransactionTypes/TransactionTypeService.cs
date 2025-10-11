using AutoMapper;
using Bank.Application.Contracts.Dtos.TransactionTypes;
using Bank.Application.Contracts.Services.TransactionTypes;
using Bank.Domain.Entities.TransactionTypes;
using Bank.Domain.Managers.TransactionTypes;
using Bank.Domain.Models.TransactionTypes;

namespace Bank.Application.Services.TransactionTypes;

public class TransactionTypeService : ITransactionTypeService
{
    private readonly IMapper _objectMapper;
    private readonly TransactionTypeManager _transactionTypeManager;

    public TransactionTypeService(IMapper objectMapper, TransactionTypeManager transactionTypeManager)
    {
        _objectMapper = objectMapper;
        _transactionTypeManager = transactionTypeManager;
    }

    public async Task<TransactionTypeResponseDto> CreateAsync(TransactionTypeCreateDto input)
    {
        var createModel = _objectMapper.Map<TransactionTypeCreateDto, TransactionTypeCreateModel>(input);
        var transactionType = await _transactionTypeManager.CreateAsync(createModel);
        var responseDto = _objectMapper.Map<TransactionType, TransactionTypeResponseDto>(transactionType);
        return responseDto;
    }

    public async Task<TransactionTypeResponseDto> UpdateAsync(int id, TransactionTypeUpdateDto input)
    {
        var updateModel = _objectMapper.Map<TransactionTypeUpdateDto, TransactionTypeUpdateModel>(input);
        var transactionType = await _transactionTypeManager.UpdateAsync(id, updateModel);
        var responseDto = _objectMapper.Map<TransactionType, TransactionTypeResponseDto>(transactionType);
        return responseDto;
    }

    public async Task<TransactionTypeResponseDto> DeleteAsync(int id)
    {
        var deletedTransactionType = await _transactionTypeManager.DeleteAsync(id);
        var deletedData = _objectMapper.Map<TransactionType, TransactionTypeResponseDto>(deletedTransactionType);
        return deletedData;
    }

    public async Task<TransactionTypeResponseDto> GetByIdAsync(int id)
    {
        var card = await _transactionTypeManager.GetByIdAsync(id);
        var getData = _objectMapper.Map<TransactionType, TransactionTypeResponseDto>(card);
        return getData;
    }

    public async Task<IEnumerable<TransactionTypeResponseDto>> GetListAsync()
    {
        var transactionTypes = await _transactionTypeManager.GetListAsync(c => true);
        var listedData =
            _objectMapper.Map<IEnumerable<TransactionType>, IEnumerable<TransactionTypeResponseDto>>(transactionTypes);
        return listedData;
    }
}