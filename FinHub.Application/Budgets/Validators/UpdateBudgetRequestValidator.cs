using FinHub.Application.Budgets.Dtos;
using FluentValidation;

namespace FinHub.Application.Budgets.Validators;

public class UpdateBudgetRequestValidator : AbstractValidator<UpdateBudgetRequest>
{
    public UpdateBudgetRequestValidator()
    {
        RuleFor(x => x.AmountLimit)
            .GreaterThan(0).WithMessage("Budget limit must be strictly greater than zero.");
    }
}