using Bank.Application.Contracts.Dtos.AuditLogs;
using Bank.Application.Contracts.Services.AuditLogs;
using Microsoft.AspNetCore.Mvc;

namespace Bank.Api.Controllers.AuditLogs;

[ApiController]
[Route("api/[controller]")]
public class AuditLogController : ControllerBase
{
    private readonly IAuditLogService _auditLogService;

    public AuditLogController(IAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }
    /// <summary>
    /// Tüm logları listeleme işlemini gerçekleştirir.
    /// </summary>
    [HttpGet]
    
    public async Task<IEnumerable<AuditLogResponseDto>> GetList()
    {
        return await _auditLogService.GetAllLogsAsync();

    }
    
}