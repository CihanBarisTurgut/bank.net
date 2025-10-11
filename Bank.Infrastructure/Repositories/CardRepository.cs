using Bank.Domain.Entities.Cards;
using Bank.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bank.Infrastructure.Repositories;

public class CardRepository<TContext> : EfRepository<Card, TContext>, ICardRepository
    where TContext : DbContext
{
    public CardRepository(TContext context) : base(context)
    {
    }
}