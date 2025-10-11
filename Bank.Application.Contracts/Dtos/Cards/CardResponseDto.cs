namespace Bank.Application.Contracts.Dtos.Cards;

public class CardResponseDto : CardBaseDto
{
    public int Id { get; set; }
    public bool IsDeleted { get; set; }
}