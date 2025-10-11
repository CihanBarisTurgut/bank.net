using Bank.Domain.Constants.Cards;
using Bank.Domain.Entities.Cards;
using Bank.Domain.Events.BankTransactions.Transfers;
using Bank.Domain.Exceptions;
using Bank.Domain.Models.BankTransactions.Transfers;
using Bank.Domain.Repositories;
using MediatR;

namespace Bank.Domain.Managers.BankTransactions.Transfers;

public class TransferManager : DomainService<Card>
{
    private readonly IRepository<Card> _cardRepository;
    private readonly IMediator _mediator;


    public TransferManager(IRepository<Card> cardRepository, IMediator mediator)
        : base(cardRepository, CardExceptions.NotFound)
    {
        _cardRepository = cardRepository;
        _mediator = mediator;
    }

    public async Task<TransferResultModel> Transfer(TransferCreateModel model)
    {
        //sender iban ile bağlı olduğu aktif kartı getirir. Her halükarda 1 tane aktif hesap kartı bulunur.
        var senderAccountCard = await TransferValidationAsync(model.SenderIban);
        var receiverAccountCard = await TransferValidationAsync(model.ReceiverIban);


        var oldSenderBalance = senderAccountCard.Balance;
        var newSenderBalance = senderAccountCard.Balance - model.Amount;
        var oldReceiverBalance = receiverAccountCard.Balance;
        var newReceiverBalance = receiverAccountCard.Balance + model.Amount;

        if (newSenderBalance < 0)
            throw new BusinessException(CardExceptions.AccountBalanceNotNegative);

        senderAccountCard.Balance = newSenderBalance;
        receiverAccountCard.Balance = newReceiverBalance;

        var result = new TransferResultModel
        {
            SenderIban = model.SenderIban,
            ReceiverIban = model.ReceiverIban,
            Amount = model.Amount,
            Description = model.Description,
            OldSenderBalance = oldSenderBalance,
            NewSenderBalance = newSenderBalance,
            OldReceiverBalance = oldReceiverBalance,
            NewReceiverBalance = newReceiverBalance,
        };

        await base.UpdateAsync(senderAccountCard);
        await base.UpdateAsync(receiverAccountCard);


        var transferEvent = new TransferCompletedEvent(
            senderAccountCard.Id,
            receiverAccountCard.Id,
            model.SenderIban,
            model.ReceiverIban,
            model.Amount ?? 0m,
            model.Description);
        await _mediator.Publish(transferEvent);
        return result;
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
    public async Task<Card?> TransferValidationAsync(string iban)
    {
        var transferIban = await FindByIbanWithEntitiesAsync(iban);
        if (transferIban == null)
            throw new NotFoundException();
        if (transferIban.Account.StatusId != 1)
            throw new ValidationException();
        if (transferIban.Customer.StatusId != 1)
            throw new ValidationException();

        return transferIban;
    }
}