using Bank.Domain.Constants.Cards;
using Bank.Domain.Entities.Cards;
using Bank.Domain.Events.BankTransactions.Expenses;
using Bank.Domain.Exceptions;
using Bank.Domain.Models.BankTransactions.Expenses;
using Bank.Domain.Repositories;
using MediatR;

namespace Bank.Domain.Managers.BankTransactions.Expenses;

public class ExpenseManager : DomainService<Card>
{
    private readonly IRepository<Card> _cardRepository;
    private readonly IMediator _mediator;

    public ExpenseManager(IRepository<Card> cardRepository, IMediator mediator)
        : base(cardRepository, CardExceptions.NotFound)
    {
        _mediator = mediator;
        _cardRepository = cardRepository;
    }


    public async Task<ExpenseResultModel> Expense(ExpenseCreateModel model)
    {
        var existingCard = await ExpenseValidationAsync(model.CardId);


        if (existingCard.CardTypeId == 1)
        {
            if (existingCard.Account.StatusId != 1)
                throw new ValidationException(CardExceptions.AccountStatusIdNotActive);
            // işlemleri yap

            var oldBalance = existingCard.Balance;
            var newBalance = existingCard.Balance - model.Amount;
            // hesap eksiye düşme kontrolü
            if (newBalance < 0)
                throw new BusinessException(CardExceptions.AccountBalanceNotNegative);

            existingCard.Balance = newBalance;

            var result = new ExpenseResultModel
            {
                CardId = model.CardId,
                Amount = model.Amount,
                Description = model.Description,
                OldBalance = oldBalance,
                NewBalance = newBalance
            };
            await base.UpdateAsync(existingCard);

            var expenseEvent = new ExpenseCompletedEvent(
                existingCard.Id,
                model.Amount,
                model.Description);
            await _mediator.Publish(expenseEvent);
            return result;
        }

        if (existingCard.CardTypeId == 2)
        {
            var oldBalance = existingCard.Balance;
            var newBalance = existingCard.CreditCardLimit - (existingCard.CreditCardCurrentDebt + model.Amount);
            if (newBalance < 0)
                throw new BusinessException(CardExceptions.CreditCardBalanceNotNegative);

            existingCard.Balance = newBalance;
            existingCard.CreditCardCurrentDebt += model.Amount;

            var result = new ExpenseResultModel
            {
                CardId = model.CardId,
                Amount = model.Amount,
                Description = model.Description,
                OldBalance = oldBalance,
                NewBalance = newBalance
            };
            await base.UpdateAsync(existingCard);
            var expenseEvent = new ExpenseCompletedEvent(
                existingCard.Id,
                model.Amount,
                model.Description);
            await _mediator.Publish(expenseEvent);
            return result;
        }


        throw new ValidationException(CardExceptions.InvalidCardType);
    }

    public async Task<Card?> FindWithEntitiesAsync(int Id)
    {
        return await _repository.FindWithIncludesAsync(Id, default, a => a.Customer, a => a.Account);
    }

    //refactoring 
    public async Task<Card?> ExpenseValidationAsync(int cardId)
    {
        var existingCard = await FindWithEntitiesAsync(cardId);
        if (existingCard == null)
            throw new NotFoundException(CardExceptions.NotFound);
        if (existingCard.StatusId != 1)
            throw new ValidationException(CardExceptions.StatusIdNotActive);

        if (existingCard.Customer.StatusId != 1)
            throw new ValidationException(CardExceptions.CustomerStatusIdNotActive);

        return existingCard;
    }
}