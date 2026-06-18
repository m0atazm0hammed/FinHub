using FinHub.Application.Budgets.Dtos;
using FluentValidation;

namespace FinHub.Application.Budgets.Validators;

public class CreateBudgetRequestValidator : AbstractValidator<CreateBudgetRequest>
{
    public CreateBudgetRequestValidator()
    {
        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("Category ID is required.");

        RuleFor(x => x.AmountLimit)
            .GreaterThan(0).WithMessage("Budget limit must be greater than zero.");

        RuleFor(x => x.Month)
            .InclusiveBetween(1, 12).WithMessage("Month must be a valid calendar month (1-12).");

        RuleFor(x => x.Year)
            .GreaterThanOrEqualTo(DateTime.UtcNow.Year - 1).WithMessage("Year is out of valid range.");
    }
}