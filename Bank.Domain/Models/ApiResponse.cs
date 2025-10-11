using Bank.Domain.Enums;

namespace Bank.Domain.Models;

public class ApiResponse<T>
{
    public List<string> Errors { get; set; } = new List<string>();
    public string Stack { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool Success { get; set; }
    public int Status { get; set; }
    public T Data { get; set; }
}