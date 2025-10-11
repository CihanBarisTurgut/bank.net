using Bank.Application.Contracts.Dtos.Accounts;
using Bank.Domain.Constants.Accounts;
using FluentValidation;

namespace Bank.Application.Contracts.FluentValidations.Accounts;

public class AccountCreateDtoValidator : AbstractValidator<AccountCreateDto>
{
    public AccountCreateDtoValidator()
    {
        RuleFor(x => x.Iban)
            .NotEmpty()
            .WithMessage(AccountExceptions.ValidationExceptions.IbanNotNull)
            .Length(26)
            .WithMessage(AccountExceptions.ValidationExceptions.IbanMustBe26);

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(AccountExceptions.ValidationExceptions.NameNotNull)
            .MaximumLength(50)
            .WithMessage(AccountExceptions.ValidationExceptions.NameMax50);
    }
}