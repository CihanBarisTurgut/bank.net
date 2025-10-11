using Bank.Application.Attributes;
using Bank.Application.Contracts.Dtos.Accounts;
using Bank.Application.Contracts.Services.Accounts;
using Microsoft.AspNetCore.Mvc;

namespace Bank.Api.Controllers.Accounts;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    /// <summary>
    /// Hesap ekleme işlemini gerçekleştirir.
    /// </summary>
    [HttpPost]
    [PrettyMessage("Hesap oluşturuldu mail gönderildi.","Hata var!")]
    public async Task<AccountResponseDto> Create([FromBody] AccountCreateDto dto)
    {
        return await _accountService.CreateAsync(dto);
    }

    /// <summary>
    /// Id ile hesap güncelleme işlemini gerçekleştirir.
    /// </summary>
    [HttpPut("{id}")]
    [PrettyMessage("Hesap güncellendi", "Hata!")]
    public async Task<AccountResponseDto> Update(int id, [FromBody] AccountUpdateDto dto)
    {
        return await _accountService.UpdateAsync(id, dto);
        
    }

    /// <summary>
    /// Id ile hesap silme işlemini gerçekleştirir.
    /// </summary>
    [HttpDelete("{id}")]
    [PrettyMessage("success", "error")]
    public async Task<AccountResponseDto> Delete(int id)
    {
        return await _accountService.DeleteAsync(id);
    }


    /// <summary>
    /// Tüm hesapları listeleme işlemini gerçekleştirir.
    /// </summary>
    [HttpGet]
    public async Task<IEnumerable<AccountResponseDto>> GetList()
    {
       return  await _accountService.GetListAsync();

    }

    /// <summary>
    /// Id ile hesap listeleme işlemini gerçekleştirir.
    /// </summary>
    [HttpGet("details/{id}")]
    public async Task<AccountResponseDto> GetById(int id)
    {
        return await _accountService.GetByIdAsync(id);
    }
}