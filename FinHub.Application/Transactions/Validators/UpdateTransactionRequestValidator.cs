using FinHub.Application.Transactions.Dtos;
using FluentValidation;

namespace FinHub.Application.Transactions.Validators;

public class UpdateTransactionRequestValidator : AbstractValidator<UpdateTransactionRequest>
{
    public UpdateTransactionRequestValidator()
    {
        RuleFor(x => x.AccountId)
            .NotEmpty().WithMessage("Source Account ID is required.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Transaction amount must be strictly greater than zero.");

        RuleFor(x => x.Description)
            .MaximumLength(250).WithMessage("Description cannot exceed 250 characters.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid transaction type specified.");
    }
}