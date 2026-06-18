using FinHub.Application.Transactions.Dtos;
using FluentValidation;

namespace FinHub.Application.Transactions.Validators;

public class CreateTransactionRequestValidator : AbstractValidator<CreateTransactionRequest>
{
    public CreateTransactionRequestValidator()
    {
        RuleFor(x => x.AccountId)
            .NotEmpty().WithMessage("Account ID is required.")
            .NotEqual(Guid.Empty).WithMessage("Account ID cannot be an empty GUID.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Transaction amount must be strictly greater than zero.");

        RuleFor(x => x.Description)
            .MaximumLength(250).WithMessage("Description cannot exceed 250 characters.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid transaction type specified.");

        RuleFor(x => x.TransactionDate)
            .NotEmpty().WithMessage("Transaction date is required.")
            .LessThanOrEqualTo(DateTime.UtcNow.AddMinutes(5))
            .WithMessage("Transaction date cannot be set in the future.");
    }
}