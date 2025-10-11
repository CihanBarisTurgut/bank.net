using Bank.Application.Contracts.Dtos.Stasuses;

namespace Bank.Application.Contracts.Services.Statuses;

public interface IStatusService
{
    Task<StatusResponseDto> CreateAsync(StatusCreateDto input);
    Task<StatusResponseDto> UpdateAsync(int id, StatusUpdateDto input);
    Task<StatusResponseDto> DeleteAsync(int id);
    Task<StatusResponseDto> GetByIdAsync(int id);

    Task<IEnumerable<StatusResponseDto>> GetListAsync();
}