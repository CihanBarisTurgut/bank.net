namespace Bank.Application.Contracts.Dtos.Customers;

public class CustomerBaseDto
{
    public string Name { get; set; }
    public DateTime BirthDate { get; set; }
    public string BirthPlace { get; set; }
    public decimal RiskLimit { get; set; }
    public int StatusId { get; set; }
}