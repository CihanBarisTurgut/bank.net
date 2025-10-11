using Bank.Domain.Constants.Cards;
using Bank.Domain.Entities.Cards;
using Bank.Domain.Events.BankTransactions.Deposits;
using Bank.Domain.Exceptions;
using Bank.Domain.Models.BankTransactions;
using Bank.Domain.Repositories;
using MediatR;

namespace Bank.Domain.Managers.BankTransactions.Deposits;

public class DepositManager : DomainService<Card>
{
    private readonly IRepository<Card> _cardRepository;
    private readonly IMediator _mediator;

    public DepositManager(IRepository<Card> cardRepository,
        IMediator mediator)
        : base(cardRepository,
            CardExceptions.NotFound)
    {
        _mediator = mediator;
        _cardRepository = cardRepository;
    }


    public async Task<DepositResultModel> Deposit(DepositCreateModel model)
    {
        var existingCard = await DepositValidationAsync(model.CardId);

        if (existingCard.CardTypeId == 1)
        {
            if (existingCard.Account.StatusId != 1)
                throw new ValidationException(CardExceptions.AccountStatusIdNotActive);
            // işlemleri yap

            var oldBalance = existingCard.Balance;
            existingCard.Balance += model.Amount;

            var result = new DepositResultModel
            {
                CardId = model.CardId,
                Amount = model.Amount,
                Description = model.Description,
                OldBalance = oldBalance,
                NewBalance = oldBalance + model.Amount
            };

            await base.UpdateAsync(existingCard);

            var depositEvent = new DepositCompletedEvent(
                existingCard.Id,
                model.Amount,
                model.Description);
            await _mediator.Publish(depositEvent);
            return result;
        }

        if (existingCard.CardTypeId == 2)
            throw new ValidationException(CardExceptions.CantDepositCreditCard);

        throw new ValidationException(CardExceptions.InvalidCardType);
    }


    public async Task<Card?> FindWithEntitiesAsync(int Id)
    {
        return await _repository.FindWithIncludesAsync(Id,
            default,
            a => a.Customer,
            a => a.Account);
    }

    //refactoring
    public async Task<Card?> DepositValidationAsync(int cardId)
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