using Bank.Domain.Entities.Customers;
using Bank.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bank.Infrastructure.Repositories;

public class CustomerRepository<TContext> : EfRepository<Customer, TContext>, ICustomerRepository
    where TContext : DbContext
{
    public CustomerRepository(TContext context) : base(context)
    {
    }
}