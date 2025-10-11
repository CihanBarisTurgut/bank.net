using System.Linq.Expressions;
using Bank.Domain.Entities.Transactions;
using Bank.Domain.Repositories;

namespace Bank.Domain.Managers.Transactions;

public class TransactionManager : DomainService<Transaction>
{
    public TransactionManager(IRepository<Transaction> _repository)
        : base(_repository, "İşlemler bulunamadı!")
    {
    }

    public async Task<IEnumerable<Transaction>> GetListAsync(Expression<Func<Transaction, bool>> predicate)
    {
        return await base.GetListAsync(predicate);
    }
}