using Bank.Application.Attributes;
using Bank.Application.Contracts.Dtos.Customers;
using Bank.Application.Contracts.Services.Customers;
using Bank.Domain.Constants;
using Microsoft.AspNetCore.Mvc;

namespace Bank.Api.Controllers.Customers;


[ApiController]
[Route("api/[controller]")]
public class CustomerController:ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }
    /// <summary>
    /// Tüm müşterileri listeleme işlemini gerçekleştirir.
    /// </summary>
    [HttpGet]
    [PrettyMessage(CustomerStatusMessages.GetSuccessfully,CustomerStatusMessages.ErrorMessage)] //örnek prettymessage 
    public async Task<IEnumerable<CustomerResponseDto>> GetList()
    {
        return await _customerService.GetListAsync();
    }

    /// <summary>
    /// Id ile müşteri listeleme işlemini gerçekleştirir.
    /// </summary>
    [HttpGet("details/{id}")]
    public async Task<CustomerResponseDto> GetById(int id)
    {
        return await _customerService.GetByIdAsync(id);
    }
    
    /// <summary>
    /// Müşteri ekleme işlemini gerçekleştirir.
    /// </summary>
    [HttpPost]
    public async Task<CustomerResponseDto> Create([FromBody] CustomerCreateDto  dto)
    {
       return await _customerService.CreateAsync(dto);
      
    }

    /// <summary>
    /// Id ile müşteri güncelleme işlemini gerçekleştirir.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<CustomerResponseDto> Update(int id, [FromBody] CustomerUpdateDto dto)
    {
       return await _customerService.UpdateAsync(id,dto);
       
    }

    /// <summary>
    /// Id ile müşteri silme işlemini gerçekleştirir.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<CustomerResponseDto> Delete(int id)
    {
        return await _customerService.DeleteAsync(id);
    }
}