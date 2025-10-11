using AutoMapper;
using Bank.Application.Contracts.Dtos.Customers;
using Bank.Application.Contracts.Services.Customers;
using Bank.Domain.Entities.Customers;
using Bank.Domain.Managers.Customers;
using Bank.Domain.Models;

namespace Bank.Application.Services.Customers;

public class CustomerService : ICustomerService
{
    private readonly IMapper _objectMapper;
    private readonly CustomerManager _customerManager;

    public CustomerService(
        IMapper objectMapper,
        CustomerManager customerManager)
    {
        _objectMapper = objectMapper;
        _customerManager = customerManager;
    }

    public async Task<CustomerResponseDto> CreateAsync(CustomerCreateDto input)
    {
        var createModel = _objectMapper.Map<CustomerCreateDto, CustomerCreateModel>(input);
        var customer = await _customerManager.CreateAsync(createModel);
        var responseDto = _objectMapper.Map<Customer, CustomerResponseDto>(customer);
        return responseDto;
    }

    public async Task<CustomerResponseDto> UpdateAsync(int id, CustomerUpdateDto input)
    {
        var updateModel = _objectMapper.Map<CustomerUpdateDto, CustomerUpdateModel>(input);
        var updatedCustomer = await _customerManager.UpdateAsync(id, updateModel);
        var updatedData = _objectMapper.Map<Customer, CustomerResponseDto>(updatedCustomer);
        return updatedData;
    }

    public async Task<CustomerResponseDto> DeleteAsync(int id)
    {
        var deletedCustomer = await _customerManager.DeleteCustomerAsync(id);
        var deletedData = _objectMapper.Map<Customer, CustomerResponseDto>(deletedCustomer);
        return deletedData;
    }

    public async Task<IEnumerable<CustomerResponseDto>> GetListAsync()
    {
        var listedCustomer = await _customerManager.GetListAsync(c => true);
        var listedData = _objectMapper.Map<IEnumerable<Customer>, IEnumerable<CustomerResponseDto>>(listedCustomer);
        return listedData;
    }


    public async Task<CustomerResponseDto> GetByIdAsync(int id)
    {
        var customer = await _customerManager.GetByIdAsync(id);
        var getData = _objectMapper.Map<Customer, CustomerResponseDto>(customer);
        return getData;
    }
}