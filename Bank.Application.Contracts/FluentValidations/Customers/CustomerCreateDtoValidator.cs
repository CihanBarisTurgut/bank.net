using Bank.Application.Contracts.Dtos.Customers;
using Bank.Domain.Constants;
using FluentValidation;

namespace Bank.Application.Contracts.FluentValidations;

public class CustomerCreateDtoValidator : AbstractValidator<CustomerCreateDto>
{
    public CustomerCreateDtoValidator()
    {
        RuleFor(x => x.TcNo)
            .NotEmpty()
            .WithMessage(CustomerExceptions.ValidationExceptions.TcNotEmpty)
            .Length(11)
            .WithMessage(CustomerExceptions.ValidationExceptions.TcMustBe11)
            .Matches(@"^\d{11}$")
            .WithMessage(CustomerExceptions.ValidationExceptions.TcMustBeDigit);

        /*.Must(BeValidTcNo)
        .WithMessage("Geçersiz TC Kimlik No formatı");*/


        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(CustomerExceptions.ValidationExceptions.NameNotNull)
            .MaximumLength(50)
            .WithMessage(CustomerExceptions.ValidationExceptions.NameMaxLength)
            .Matches(@"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$")
            .WithMessage(CustomerExceptions.ValidationExceptions.NameMustBeCharacter);


        RuleFor(x => x.BirthDate)
            .NotEmpty()
            .WithMessage(CustomerExceptions.ValidationExceptions.BirthDateNotNull)
            .LessThan(DateTime.Now)
            .WithMessage(CustomerExceptions.ValidationExceptions.BirthDateMustBeforeNow)
            .GreaterThan(DateTime.Now.AddYears(-120))
            .WithMessage(CustomerExceptions.ValidationExceptions.BirthDateInvalid);


        RuleFor(x => x.BirthPlace)
            .NotEmpty()
            .WithMessage(CustomerExceptions.ValidationExceptions.BirthPlaceNotNull)
            .MaximumLength(50)
            .WithMessage(CustomerExceptions.ValidationExceptions.BirthPlaceMaxLength)
            .Matches(@"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$")
            .WithMessage(CustomerExceptions.ValidationExceptions.BirthPlaceMustBeLetter);

        RuleFor(x => x.RiskLimit)
            .GreaterThanOrEqualTo(0)
            .WithMessage(CustomerExceptions.ValidationExceptions.RiskLimitMustBePositive)
            .LessThanOrEqualTo(999999999.99m)
            .WithMessage(CustomerExceptions.ValidationExceptions.RiskLimitMaxValue);

        RuleFor(x => x.StatusId)
            .GreaterThan(0)
            .WithMessage(CustomerExceptions.ValidationExceptions.StatusIdInvalid);
        /*.Must(BeValidStatusId)
        .WithMessage(CustomerExceptions.StatusIdNotFound);*/
    }
}