using FluentValidation;
using FinGuard.API.Models;

namespace FinGuard.API.Validators
{
    public class CreateTransactionRequestValidator
        : AbstractValidator<CreateTransactionRequest>
    {
        public CreateTransactionRequestValidator()
        {
            RuleFor(x => x.AccountNumber)
                .NotEmpty()
                .WithMessage("Account number is required.");

            RuleFor(x => x.Amount)
                .GreaterThan(0)
                .WithMessage("Amount must be greater than zero.");

            RuleFor(x => x.Currency)
                .NotEmpty()
                .Length(3)
                .WithMessage("Currency must be a 3-letter code.");

            RuleFor(x => x.TransactionType)
                .NotEmpty();

            RuleFor(x => x.Country)
                .NotEmpty();
        }
    }
}