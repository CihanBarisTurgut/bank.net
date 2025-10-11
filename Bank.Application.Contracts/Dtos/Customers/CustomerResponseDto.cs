namespace Bank.Application.Contracts.Dtos.Customers;

public class CustomerResponseDto : CustomerBaseDto
{
    public int Id { get; set; }
    public string TcNo { get; set; }
    public bool IsDeleted { get; set; }
}