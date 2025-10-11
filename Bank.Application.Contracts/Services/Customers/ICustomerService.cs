using Bank.Application.Contracts.Dtos.Customers;

namespace Bank.Application.Contracts.Services.Customers;

public interface ICustomerService
{
    Task<CustomerResponseDto> CreateAsync(CustomerCreateDto input);
    Task<CustomerResponseDto> UpdateAsync(int id, CustomerUpdateDto input);
    Task<CustomerResponseDto> DeleteAsync(int id); // Soft delete
    Task<CustomerResponseDto> GetByIdAsync(int id);
    Task<IEnumerable<CustomerResponseDto>> GetListAsync();
}