using System.Linq.Expressions;
using Bank.Domain.Entities.CardTypes;
using Bank.Domain.Exceptions;
using Bank.Domain.Models.CardTypes;
using Bank.Domain.Repositories;

namespace Bank.Domain.Managers.CardTypes;

public class CardTypeManager : DomainService<CardType>
{
    public CardTypeManager(IRepository<CardType> _repository)
        : base(_repository, "Kart tipi bulunamadı!")
    {
    }

    public async Task<CardType> CreateAsync(CardTypeCreateModel model)
    {
        var existingCardType = await FindAsync(c => c.Name == model.Name);
        if (existingCardType != null)
            throw new BusinessException(""); // cardtypeexceptions oluşturulacak

        var createdCardType = new CardType(
            model.Name,
            model.Description);

        await base.CreateAsync(createdCardType);
        return createdCardType;
    }

    public async Task<CardType> UpdateAsync(int id, CardTypeUpdateModel model)
    {
        var existingCardType = await FindAsync(c => c.Name == model.Name);
        if (existingCardType != null)
            throw new BusinessException("");
        existingCardType = await FindAsync(c => c.Id == id);
        if (existingCardType != null)
            throw new BusinessException("");
        existingCardType.Description = model.Description;
        existingCardType.Name = model.Name;
        await base.UpdateAsync(existingCardType);
        return existingCardType;
    }

    public async Task<CardType> DeleteAsync(int id)
    {
        var deleteCardType = await FindByIdAsync(id);
        return await base.DeleteAsync(deleteCardType);
    }

    public async Task<IEnumerable<CardType>> GetListAsync(Expression<Func<CardType, bool>> predicate)
    {
        return await base.GetListAsync(predicate);
    }

    public async Task<CardType> GetByIdAsync(int id)
    {
        return await base.FindAsync(c => c.Id == id);
    }
}