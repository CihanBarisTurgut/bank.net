using System.Linq.Expressions;
using Bank.Domain.Constants.Accounts;
using Bank.Domain.Entities.Accounts;
using Bank.Domain.Entities.Customers;
using Bank.Domain.Exceptions;
using Bank.Domain.Models.Accounts;
using Bank.Domain.Repositories;

namespace Bank.Domain.Managers.Accounts;

public class AccountManager : DomainService<Account>
{
    private readonly IRepository<Customer> _customerRepository;

    public AccountManager(
        IRepository<Account> accountRepository,
        IRepository<Customer> customerRepository
    )
        : base(accountRepository, AccountExceptions.NotFound)
    {
        _customerRepository = customerRepository;
    }


    public async Task<Account> CreateAsync(AccountCreateModel model)
    {
        // IBAN önceden var mı kontrol
        var existingAccount = await FindAsync(c => c.Iban == model.Iban);
        if (existingAccount != null)
            throw new BusinessException(AccountExceptions.AlreadyExists);

        // Customer kontrolü (Create sırasında Account yok)
        var customer = await _customerRepository.FindByIdAsync(model.CustomerId);
        CreateValidationAsync(customer);


        // Yeni Account oluştur
        var account = new Account(
            model.CustomerId,
            model.StatusId,
            model.Iban,
            model.Name
        );

        await base.CreateAsync(account);
        return account;
    }

    public async Task<Account> UpdateAsync(int id, AccountUpdateModel model)
    {
        var existingAccount = await FindAsync(c => c.Id == id); // findwithcustomerasync kullanılabilir
        if (existingAccount == null)
            throw new NotFoundException(AccountExceptions.NotFound);


        // Customer kontrolü (Update sırasında Account var) 
        var accountWithCustomer = await FindWithCustomerAsync(id);


        if (accountWithCustomer.Customer.StatusId != 1)
            throw new ValidationException(AccountExceptions.CustomerStatusIdNotActive);

        // Güncelleme işlemleri
        existingAccount.Name = model.Name;
        existingAccount.Iban = model.Iban;
        existingAccount.StatusId = model.StatusId;

        await base.UpdateAsync(existingAccount);
        return existingAccount;
    }


    public async Task<Account> DeleteAsync(int Id)
    {
        // Account var mı kontrol et
        var account = await DeleteValidationAsync(Id);

        // DomainService’in generic Delete metodunu kullan
        await base.DeleteAsync(account);

        return account;
    }

    public async Task<IEnumerable<Account>> GetListAsync(Expression<Func<Account, bool>> predicate)
    {
        // DomainService FindAsync kullanılıyor
        return await base.GetListAsync(predicate);
    }

    public async Task<Account> GetByIdAsync(int Id)
    {
        // DomainService GetListAsync kullanılıyor
        return await base.FindAsync(c => c.Id == Id);
    }


    public async Task<Account?> FindWithCustomerAsync(int Id)
    {
        return await _repository.FindWithIncludesAsync(Id, default, a => a.Customer);
    }

    //refactoring
    public void CreateValidationAsync(Customer? customer)
    {
        if (customer == null)
            throw new NotFoundException(AccountExceptions.CustomerNotFound);

        if (customer.StatusId != 1)
            throw new ValidationException(AccountExceptions.CustomerStatusIdNotActive);
    }

    public async Task<Account?> DeleteValidationAsync(int accountId)
    {
        var account = await FindWithCustomerAsync(accountId);

        if (account == null)
            throw new NotFoundException(AccountExceptions.NotFound);

        // Customer kontrolü

        if (account.Customer.StatusId != 1)
            throw new ValidationException(AccountExceptions.CustomerStatusIdNotActive);

        // Account kontrolleri

        if (account.StatusId != 1)
            throw new ValidationException(AccountExceptions.StatusIdNotActive);

        return account;
    }
}