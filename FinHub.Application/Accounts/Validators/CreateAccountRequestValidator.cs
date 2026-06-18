using FinHub.Application.Accounts.Dtos;
using FluentValidation;

namespace FinHub.Application.Accounts.Validators;

public class CreateAccountRequestValidator : AbstractValidator<CreateAccountRequest>
{
    public CreateAccountRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Account name is required.")
            .MaximumLength(100).WithMessage("Account name cannot exceed 100 characters.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid account type.");

        RuleFor(x => x.StartingBalance)
            .GreaterThanOrEqualTo(0).WithMessage("Starting balance cannot be negative.");
    }
}