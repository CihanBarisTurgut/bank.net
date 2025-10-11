using System.Linq.Expressions;
using Bank.Domain.Constants.Cards;
using Bank.Domain.Entities.Accounts;
using Bank.Domain.Entities.Cards;
using Bank.Domain.Entities.Customers;
using Bank.Domain.Exceptions;
using Bank.Domain.Models.Cards;
using Bank.Domain.Repositories;

namespace Bank.Domain.Managers.Cards;

public class CardManager : DomainService<Card>
{
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<Account> _accountRepository;
    private readonly IRepository<Card> _cardRepository;


    public CardManager(IRepository<Card> cardRepository, IRepository<Customer> customerRepository,
        IRepository<Account> accountRepository) : base(cardRepository, CardExceptions.NotFound)
    {
        _customerRepository = customerRepository;
        _accountRepository = accountRepository;
        _cardRepository = cardRepository;
    }


    public async Task<Card> CreateAsync(CardCreateModel model)
    {
        var existingCard = await FindAsync(c => c.CardNumber == model.CardNumber);
        if (existingCard != null)
            throw new BusinessException(CardExceptions.AlreadyExists);

        // repository kullanmak zorunda kaldım
        var customer = await _customerRepository.FindByIdAsync(model.CustomerId);


        if (customer == null)
            throw new NotFoundException(CardExceptions.CustomerNotFound);

        if (customer.StatusId != 1)
            throw new ValidationException(CardExceptions.CustomerStatusIdNotActive);

        // hesap kartı ekleme
        if (model.AccountId.HasValue && model.CardTypeId == 1)
        {
            var account = await _accountRepository.FindByIdAsync(model.AccountId.Value);
            //global filterdan dolayı gelmeyecek isdelete

            if (account.StatusId != 1)
                throw new ValidationException(CardExceptions.AccountStatusIdNotActive);

            model.CreditCardLimit = null;
            model.CreditCardCurrentDebt = null;

            var activeCard = await GetActiveAccountCardCountAsync(model.AccountId);

            var createdCard = new Card(
                model.CustomerId,
                model.AccountId,
                model.CardTypeId,
                model.StatusId,
                model.CardNumber,
                model.ExpiryMonth,
                model.ExpiryYear,
                model.Cvv,
                model.CreditCardLimit,
                model.CreditCardCurrentDebt,
                model.Balance);
            if (activeCard == 0)
            {
                await base.CreateAsync(createdCard);
                return createdCard;
            }

            if (activeCard == 1)
            {
                if (model.StatusId != 1)
                {
                    await base.CreateAsync(createdCard);
                    return createdCard;
                }

                throw new ValidationException(CardExceptions.NotExistsActiveAccountCardMoreThanOne);
            }
        }

        if (model.AccountId.HasValue && model.CardTypeId == 2)
            throw new BusinessException(CardExceptions.CreditCardNotLinkedAccount);

        if (!model.AccountId.HasValue && model.CardTypeId == 1)
            throw new BusinessException(CardExceptions.AccountCardNotLinkedAccount);

        // kredi kartı ekleme
        if (!model.AccountId.HasValue && model.CardTypeId == 2)
        {
            if (customer.RiskLimit < model.CreditCardLimit)
                throw new BusinessException(CardExceptions.CreditCardLimitNotMoreThanRiskLimit);
            model.AccountId = null;
            var balance = model.CreditCardLimit - model.CreditCardCurrentDebt;
            var card = new Card(
                model.CustomerId,
                model.AccountId,
                model.CardTypeId,
                model.StatusId,
                model.CardNumber,
                model.ExpiryMonth,
                model.ExpiryYear,
                model.Cvv,
                model.CreditCardLimit,
                model.CreditCardCurrentDebt,
                balance
            );
            await base.CreateAsync(card);
            return card;
        }


        throw new ValidationException(CardExceptions.InvalidCardType);
    }

    public async Task<Card> UpdateAsync(int id, CardUpdateModel model)
    {
        //böyle bir kart var mı, varsa isdeleted status, accountunun isdeleted status, customerinin isdeleted status
        //kart yoksa kart bulunamadı exception
        var card = await FindWithEntitiesAsync(id);

        if (card == null)
            throw new NotFoundException(CardExceptions.NotFound);


        // hesap kartı
        if (card.CardTypeId == 1)
        {
            if (card.Account.StatusId != 1)
                throw new ValidationException(CardExceptions.AccountStatusIdNotActive);
            if (card.Customer.StatusId != 1)
                throw new ValidationException(CardExceptions.CustomerStatusIdNotActive);

            var activeCard = await GetActiveAccountCardCountAsync();

            if (activeCard == 0)
            {
                card.StatusId = model.StatusId;
                card.CardNumber = model.CardNumber;
                card.Cvv = model.Cvv;
                card.ExpiryMonth = model.ExpiryMonth;
                card.ExpiryYear = model.ExpiryYear;
                card.CreditCardLimit = null;
                card.CreditCardCurrentDebt = null;
                card.Balance = model.Balance;
                await base.UpdateAsync(card);
                return card;
            }

            if (activeCard == 1)
            {
                if (model.StatusId != 1)
                {
                    card.StatusId = model.StatusId;
                    card.CardNumber = model.CardNumber;
                    card.Cvv = model.Cvv;
                    card.ExpiryMonth = model.ExpiryMonth;
                    card.ExpiryYear = model.ExpiryYear;
                    card.CreditCardLimit = null;
                    card.CreditCardCurrentDebt = null;
                    card.Balance = model.Balance;
                    await base.UpdateAsync(card);
                    return card;
                }
            }

            throw new BusinessException(CardExceptions.NotExistsActiveAccountCardMoreThanOne);
        }

        //kredi kartı
        if (card.CardTypeId == 2)
        {
            if (card.Customer.StatusId != 1)
                throw new ValidationException(CardExceptions.CustomerStatusIdNotActive);

            card.AccountId = null;
            card.CardNumber = model.CardNumber;
            card.Cvv = model.Cvv;
            card.ExpiryMonth = model.ExpiryMonth;
            card.ExpiryYear = model.ExpiryYear;
            card.CreditCardLimit = model.CreditCardLimit;
            card.CreditCardCurrentDebt = model.CreditCardCurrentDebt;
            card.Balance = model.CreditCardLimit - model.CreditCardCurrentDebt;
            card.StatusId = model.StatusId;
            await base.UpdateAsync(card);
            return card;
        }

        throw new ValidationException(CardExceptions.InvalidCardType);
    }

    public async Task<Card> DeleteAsync(int id)
    {
        // entity'nin parametredeki entitysini ve ilişkili entitylerini getirir
        var card = await FindWithEntitiesAsync(id);

        if (card == null)
            throw new NotFoundException(CardExceptions.NotFound);

        if (card.StatusId != 1)
            throw new ValidationException(CardExceptions.StatusIdNotActive);

        if (card.Account.StatusId != 1)
            throw new ValidationException(CardExceptions.AccountStatusIdNotActive);

        if (card.Customer.StatusId != 1)
            throw new ValidationException(CardExceptions.CustomerStatusIdNotActive);

        await base.DeleteAsync(card);

        return card;
    }

    public async Task<IEnumerable<Card>> GetListAsync(Expression<Func<Card, bool>> predicate)
    {
        return await base.GetListAsync(predicate);
    }

    public async Task<Card> GetByIdAsync(int id)
    {
        return await base.FindAsync(c => c.Id == id);
    }


    public async Task<Card?> FindWithEntitiesAsync(int Id)
    {
        return await _repository.FindWithIncludesAsync(Id, default, a => a.Customer, a => a.Account);
    }

    public async Task<int> GetActiveAccountCardCountAsync(int? accountId = null)
    {
        return await _cardRepository.CountAsync(c =>
            c.StatusId == 1 && c.CardTypeId == 1 && (accountId == null || c.AccountId == accountId));
    }
}