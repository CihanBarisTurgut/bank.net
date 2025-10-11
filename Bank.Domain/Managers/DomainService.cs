using System.Linq.Expressions;
using Bank.Domain.Repositories;

namespace Bank.Domain.Managers;

public class DomainService<T> where T : class
{
    protected readonly IRepository<T> _repository;
    private readonly string _notFoundExceptionMessage;

    public DomainService(IRepository<T> repository, string notFoundExceptionMessage)
    {
        _repository = repository;
        _notFoundExceptionMessage = notFoundExceptionMessage;
    }

    public async Task<T> FindAsync(Expression<Func<T, bool>> predicate)
    {
        var entity = await _repository.FindAsync(predicate, CancellationToken.None);
        return entity;
    }

    public async Task<T?> FindByIdAsync(int id)
    {
        var entity = await _repository.FindByIdAsync(id, CancellationToken.None);
        return entity;
    }

    public async Task<IEnumerable<T>> GetListAsync(Expression<Func<T, bool>> predicate)
    {
        return await _repository.GetListAsync(predicate, CancellationToken.None);
    }

    public virtual async Task<T> CreateAsync(T entity)
    {
        await _repository.CreateAsync(entity, CancellationToken.None);
        return entity;
    }

    public virtual async Task<T> UpdateAsync(T entity)
    {
        await _repository.UpdateAsync(entity, CancellationToken.None);

        return entity;
    }

    public virtual async Task<T> DeleteAsync(T entity)
    {
        await _repository.DeleteAsync(entity, CancellationToken.None);
        return entity;
    }
}