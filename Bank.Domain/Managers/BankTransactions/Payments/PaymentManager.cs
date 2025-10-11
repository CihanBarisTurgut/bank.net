using Bank.Domain.Constants.Cards;
using Bank.Domain.Entities.Cards;
using Bank.Domain.Events.BankTransactions.Payments;
using Bank.Domain.Exceptions;
using Bank.Domain.Models.BankTransactions.Payments;
using Bank.Domain.Repositories;
using MediatR;

namespace Bank.Domain.Managers.BankTransactions.Payments;

public class PaymentManager : DomainService<Card>
{
    private readonly IRepository<Card> _cardRepository;
    private readonly IMediator _mediator;

    public PaymentManager(IRepository<Card> cardRepository, IMediator mediator)
        : base(cardRepository, CardExceptions.NotFound)
    {
        _cardRepository = cardRepository;
        _mediator = mediator;
    }

    public async Task<PaymentResultModel> Payment(PaymentCreateModel model)
    {
        var senderIban = await PaymentIbanValidationAsync(model.SenderIban);
        var paidCard = await PaidCardValidationAsync(model.PaidCardId);

        var senderIbanOldBalance = senderIban.Balance;
        var paidCardOldBalance = paidCard.Balance;
        var senderIbanNewBalance = senderIban.Balance - model.Amount;
        var paidCardNewBalance = paidCard.Balance + model.Amount;

        if (senderIbanNewBalance < 0)
            throw new BusinessException(CardExceptions.AccountBalanceNotNegative);
        if (paidCardNewBalance > paidCard.CreditCardLimit)
            throw new BusinessException(CardExceptions.MaxPayment);

        senderIban.Balance = senderIbanNewBalance;
        paidCard.CreditCardCurrentDebt -= model.Amount;
        paidCard.Balance = paidCardNewBalance;

        var result = new PaymentResultModel
        {
            SenderIban = model.SenderIban,
            PaidCardId = model.PaidCardId,
            Amount = model.Amount,
            Description = model.Description,
            OldSenderBalance = senderIbanOldBalance,
            NewSenderBalance = senderIbanNewBalance,
            OldPaidCardBalance = paidCardOldBalance,
            NewPaidCardBalance = paidCardNewBalance
        };

        await base.UpdateAsync(senderIban);
        await base.UpdateAsync(paidCard);

        var paymentEvent = new PaymentCompletedEvent(
            senderIban.Id,
            model.SenderIban,
            paidCard.Id,
            model.Amount,
            model.Description);
        await _mediator.Publish(paymentEvent);

        return result;
    }


    public async Task<Card?> FindWithEntitiesAsync(int Id)
    {
        return await _repository.FindWithIncludesAsync(Id, default, a => a.Customer, a => a.Account);
    }

    public async Task<Card?> FindByIbanWithEntitiesAsync(string iban)
    {
        return await _cardRepository.FirstOrDefaultWithIncludesAsync(
            c => c.Account.Iban == iban && c.StatusId == 1,
            default,
            c => c.Customer,
            c => c.Account
        );
    }

    //refactoring
    public async Task<Card?> PaidCardValidationAsync(int cardId)
    {
        var paidCard = await FindWithEntitiesAsync(cardId);
        if (paidCard == null)
            throw new NotFoundException();
        if (paidCard.StatusId != 1)
            throw new ValidationException();
        if (paidCard.Customer.StatusId != 1)
            throw new ValidationException();
        if (paidCard.CardTypeId != 2)
            throw new ValidationException(CardExceptions.PaidCardMustBeCreditCard);

        return paidCard;
    }

    public async Task<Card?> PaymentIbanValidationAsync(string iban)
    {
        var paymentIban = await FindByIbanWithEntitiesAsync(iban);
        if (paymentIban == null)
            throw new NotFoundException();
        if (paymentIban.Account.StatusId != 1)
            throw new ValidationException();
        if (paymentIban.Customer.StatusId != 1)
            throw new ValidationException();

        return paymentIban;
    }
}