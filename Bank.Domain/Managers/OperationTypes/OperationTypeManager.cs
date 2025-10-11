using System.Linq.Expressions;
using Bank.Domain.Entities.OperationTypes;
using Bank.Domain.Exceptions;
using Bank.Domain.Models.OperationTypes;
using Bank.Domain.Repositories;

namespace Bank.Domain.Managers.OperationTypes;

public class OperationTypeManager : DomainService<OperationType>
{
    public OperationTypeManager(IRepository<OperationType> _repository)
        : base(_repository, "Operasyon tipi bulunamadı!")
    {
    }


    public async Task<OperationType> CreateAsync(OperationTypeCreateModel model)
    {
        var existingOperationType = await FindAsync(c => c.Name == model.Name);
        if (existingOperationType != null)
            throw new BusinessException("");

        var createdOperationType = new OperationType(
            model.Name);

        await base.CreateAsync(createdOperationType);
        return createdOperationType;
    }

    public async Task<OperationType> UpdateAsync(int id, OperationTypeUpdateModel model)
    {
        var existingOperationType = await FindAsync(c => c.Name == model.Name);
        if (existingOperationType != null)
            throw new BusinessException("");
        existingOperationType = await FindAsync(c => c.Id == id);
        if (existingOperationType != null)
            throw new BusinessException("");
        existingOperationType.Name = model.Name;
        await base.UpdateAsync(existingOperationType);
        return existingOperationType;
    }

    public async Task<OperationType> DeleteAsync(int id)
    {
        var deleteOperationType = await FindByIdAsync(id);
        return await base.DeleteAsync(deleteOperationType);
    }


    public async Task<OperationType> GetByIdAsync(int id)
    {
        return await base.FindAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<OperationType>> GetListAsync(Expression<Func<OperationType, bool>> predicate)
    {
        return await base.GetListAsync(predicate);
    }
}