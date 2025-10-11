using Bank.Domain.Entities.CardTypes;
using Bank.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bank.Infrastructure.Repositories;

public class CardTypeRepository<TContext> : EfRepository<CardType, TContext>, ICardTypeRepository
    where TContext : DbContext
{
    public CardTypeRepository(TContext context) : base(context)
    {
    }
}