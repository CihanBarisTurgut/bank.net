using Bank.Domain.Constants.Cards;
using Bank.Domain.Entities.Cards;
using Bank.Domain.Events.BankTransactions.Withdraws;
using Bank.Domain.Exceptions;
using Bank.Domain.Models.BankTransactions.Withdraws;
using Bank.Domain.Repositories;
using MediatR;

namespace Bank.Domain.Managers.BankTransactions.Withdraws;

public class WithdrawManager : DomainService<Card>
{
    private readonly IRepository<Card> _cardRepository;
    private readonly IMediator _mediator;

    public WithdrawManager(IRepository<Card> cardRepository, IMediator mediator) : base(cardRepository,
        CardExceptions.NotFound)
    {
        _cardRepository = cardRepository;
        _mediator = mediator;
    }


    public async Task<WithdrawResultModel> Withdraw(WithdrawCreateModel model)
    {
        var existingCard = await WithdrawValidationAsync(model.CardId);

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

            var result = new WithdrawResultModel
            {
                CardId = model.CardId,
                Amount = model.Amount,
                Description = model.Description,
                OldBalance = oldBalance,
                NewBalance = newBalance
            };


            await base.UpdateAsync(existingCard);

            var withdrawEvent = new WithdrawCompletedEvent(
                existingCard.Id,
                model.Amount,
                model.Description);
            await _mediator.Publish(withdrawEvent);

            return result;
        }

        if (existingCard.CardTypeId == 2)
            throw new ValidationException(CardExceptions.CantWithdrawCreditCard);

        throw new BusinessException(CardExceptions.InvalidCardType);
    }

    public async Task<Card?> FindWithEntitiesAsync(int Id)
    {
        return await _repository.FindWithIncludesAsync(Id, default, a => a.Customer, a => a.Account);
    }

    //refactoring
    public async Task<Card?> WithdrawValidationAsync(int cardId)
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