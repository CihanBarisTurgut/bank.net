using System.Linq.Expressions;

namespace Bank.Domain.Repositories;

public interface IRepository<TEntity>
    where TEntity : class

{
    public Task<bool> CreateAsync(TEntity entity, CancellationToken cancellationToken);
    public Task<bool> UpdateAsync(TEntity entity, CancellationToken cancellationToken);
    public Task<bool> DeleteAsync(TEntity entity, CancellationToken cancellationToken);

    public Task<TEntity> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken);

    Task<IEnumerable<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken);

    public Task<TEntity?> FindWithIncludesAsync(int id, CancellationToken cancellationToken,
        params Expression<Func<TEntity, object>>[] includes);

    Task<TEntity?> FindByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate);

    Task<TEntity?> FirstOrDefaultWithIncludesAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includes);
}