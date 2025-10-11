using System.Linq.Expressions;
using Bank.Domain.Entities.TransactionTypes;
using Bank.Domain.Exceptions;
using Bank.Domain.Models.TransactionTypes;
using Bank.Domain.Repositories;

namespace Bank.Domain.Managers.TransactionTypes;

public class TransactionTypeManager : DomainService<TransactionType>
{
    public TransactionTypeManager(IRepository<TransactionType> _repository)
        : base(_repository, "İşlem tipleri bulunamadı!")
    {
    }

    public async Task<TransactionType> CreateAsync(TransactionTypeCreateModel model)
    {
        var existingTransactionType = await FindAsync(c => c.Name == model.Name);
        if (existingTransactionType != null)
            throw new BusinessException("");

        var createdTransactionType = new TransactionType(
            model.Name);

        await base.CreateAsync(createdTransactionType);
        return createdTransactionType;
    }

    public async Task<TransactionType> UpdateAsync(int id, TransactionTypeUpdateModel model)
    {
        var existingTransactionType = await FindAsync(c => c.Name == model.Name);
        if (existingTransactionType != null)
            throw new BusinessException("");
        existingTransactionType = await FindAsync(c => c.Id == id);
        if (existingTransactionType != null)
            throw new BusinessException("");
        existingTransactionType.Name = model.Name;
        await base.UpdateAsync(existingTransactionType);
        return existingTransactionType;
    }

    public async Task<TransactionType> DeleteAsync(int id)
    {
        var deleteTransactionType = await FindByIdAsync(id);
        return await base.DeleteAsync(deleteTransactionType);
    }


    public async Task<TransactionType> GetByIdAsync(int id)
    {
        return await base.FindAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<TransactionType>> GetListAsync(Expression<Func<TransactionType, bool>> predicate)
    {
        return await base.GetListAsync(predicate);
    }
}