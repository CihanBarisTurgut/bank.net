using System.Linq.Expressions;
using Bank.Domain.Repositories;
using Bank.Domain.Entities.Statuses;
using Bank.Domain.Exceptions;
using Bank.Domain.Models.Statuses;

namespace Bank.Domain.Managers.Statuses;

public class StatusManager : DomainService<Status>
{
    public StatusManager(IRepository<Status> _repository)
        : base(_repository, "Durum değerleri bulunamadı!")
    {
    }


    public async Task<Status> CreateAsync(StatusCreateModel model)
    {
        var existingStatus = await FindAsync(c => c.Name == model.Name);
        if (existingStatus != null)
            throw new BusinessException("");

        var createdStatus = new Status(
            model.Name);

        await base.CreateAsync(createdStatus);
        return createdStatus;
    }

    public async Task<Status> UpdateAsync(int id, StatusUpdateModel model)
    {
        var existingStatus = await FindAsync(c => c.Name == model.Name);
        if (existingStatus != null)
            throw new BusinessException("");
        existingStatus = await FindAsync(c => c.Id == id);
        if (existingStatus != null)
            throw new BusinessException("");
        existingStatus.Name = model.Name;
        await base.UpdateAsync(existingStatus);
        return existingStatus;
    }

    public async Task<Status> DeleteAsync(int id)
    {
        var deleteStatus = await FindByIdAsync(id);
        return await base.DeleteAsync(deleteStatus);
    }


    public async Task<Status> GetByIdAsync(int id)
    {
        return await base.FindAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Status>> GetListAsync(Expression<Func<Status, bool>> predicate)
    {
        return await base.GetListAsync(predicate);
    }
}