using FinHub.Application.Budgets.Dtos;
using FinHub.Application.Common.Interfaces;
using FinHub.Application.Interfaces.Repositories;
using FinHub.Domain.Entities;
using FluentValidation;

namespace FinHub.Application.Budgets.Services;

public class BudgetService(
    IUnitOfWork unitOfWork,
    IBudgetRepository budgetRepository,
    ICategoryRepository categoryRepository,
    ICurrentUserService currentUserService,
    IValidator<CreateBudgetRequest> createValidator,
    IValidator<UpdateBudgetRequest> updateValidator) : IBudgetService
{
    public async Task<BudgetResponse> CreateBudgetAsync(CreateBudgetRequest request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId == null) throw new UnauthorizedAccessException("User is not authenticated.");

        var validationResult = await createValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid) throw new ValidationException(validationResult.Errors);

        var category = await categoryRepository.GetActiveCategoryByIdAndUserAsync(request.CategoryId, userId.Value, cancellationToken);

        if (category == null)
            throw new KeyNotFoundException("Category not found or you do not have permission to access it.");

        var existingBudget = await budgetRepository.ExistsAsync(request.CategoryId, request.Month, request.Year, cancellationToken);

        if (existingBudget)
            throw new ArgumentException("A budget for this category already exists for the specified month and year.");

        var budget = new Budget
        {
            UserId = userId.Value,
            CategoryId = request.CategoryId,
            AmountLimit = request.AmountLimit,
            Month = request.Month,
            Year = request.Year
        };

        budgetRepository.Add(budget);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new BudgetResponse
        {
            BudgetId = budget.Id,
            CategoryId = budget.CategoryId,
            CategoryName = category.Name,
            AmountLimit = budget.AmountLimit,
            Month = budget.Month,
            Year = budget.Year
        };
    }

    public async Task<List<BudgetResponse>> GetBudgetsAsync(int month, int year, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId == null) throw new UnauthorizedAccessException("User is not authenticated.");

        return await budgetRepository.GetBudgetsWithCategoryAsync(userId.Value, month, year, cancellationToken);
    }

    public async Task<BudgetResponse> UpdateBudgetAsync(Guid id, UpdateBudgetRequest request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId == null) throw new UnauthorizedAccessException("User is not authenticated.");

        var validationResult = await updateValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid) throw new ValidationException(validationResult.Errors);

        var budget = await budgetRepository.GetByIdAndUserWithCategoryAsync(id, userId.Value, cancellationToken);

        if (budget == null) throw new KeyNotFoundException("Budget not found.");

        budget.AmountLimit = request.AmountLimit;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new BudgetResponse
        {
            BudgetId = budget.Id,
            CategoryId = budget.CategoryId,
            CategoryName = budget.Category.Name,
            AmountLimit = budget.AmountLimit,
            Month = budget.Month,
            Year = budget.Year
        };
    }

    public async Task DeleteBudgetAsync(Guid id, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId == null) throw new UnauthorizedAccessException("User is not authenticated.");

        var budget = await budgetRepository.GetByIdAndUserAsync(id, userId.Value, cancellationToken);

        if (budget == null) throw new KeyNotFoundException("Budget not found.");

        budgetRepository.Remove(budget);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}