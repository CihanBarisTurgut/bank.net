using System.Linq.Expressions;
using Bank.Domain.Constants;
using Bank.Domain.Entities.Customers;
using Bank.Domain.Exceptions;
using Bank.Domain.Models;
using Bank.Domain.Repositories;

namespace Bank.Domain.Managers.Customers;

public class CustomerManager : DomainService<Customer>
{
    public CustomerManager(
        IRepository<Customer> _repository
    )
        : base(_repository, CustomerExceptions.NotFound)
    {
    }

    public async Task<Customer> CreateAsync(CustomerCreateModel model)
    {
        var existingCustomer = await FindAsync(c => c.TcNo == model.TcNo); // DomainService kullan


        if (existingCustomer != null)
        {
            throw new Exception(CustomerExceptions.AlreadyExists);
        }

        // Yeni müşteri oluştur
        var customer = new Customer(
            model.Name,
            model.TcNo,
            model.BirthDate,
            model.BirthPlace,
            model.RiskLimit = 10000,
            model.StatusId
        );

        // DomainService’in generic Create metodunu kullan
        await base.CreateAsync(customer);
        return customer;
    }

    public async Task<Customer> UpdateAsync(int customerId, CustomerUpdateModel model)
    {
        var customer = await FindAsync(c => c.Id == customerId);
        if (customer == null)
            throw new Exceptions.NotFoundException(CustomerExceptions.NotFound);

        // Güncelleme işlemleri
        customer.Name = model.Name;
        customer.BirthDate = model.BirthDate;
        customer.BirthPlace = model.BirthPlace;
        customer.RiskLimit = model.RiskLimit;
        customer.StatusId = model.StatusId;

        // Generic Update
        await base.UpdateAsync(customer);
        return customer;
    }


    public async Task<Customer> DeleteCustomerAsync(int id)
    {
        var customer = await FindAsync(c => c.Id == id);
        if (customer == null)
            throw new NotFoundException(CustomerExceptions.NotFound);

        if (customer.StatusId != 1)
            throw new ValidationException(CustomerExceptions.StatusIdNotActive);

        // DomainService’in generic Delete metodunu kullan
        await base.DeleteAsync(customer);
        return customer;
    }


    public async Task<IEnumerable<Customer>> GetListAsync(Expression<Func<Customer, bool>> predicate)
    {
        // DomainService FindAsync kullanılıyor
        return await base.GetListAsync(predicate);
    }

    public async Task<Customer> GetByIdAsync(int id)
    {
        // DomainService GetListAsync kullanılıyor
        return await base.FindAsync(c => c.Id == id);
    }
}