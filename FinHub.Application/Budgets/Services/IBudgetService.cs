using FinHub.Application.Budgets.Dtos;

namespace FinHub.Application.Budgets.Services;

public interface IBudgetService
{
    Task<BudgetResponse> CreateBudgetAsync(CreateBudgetRequest request, CancellationToken cancellationToken);
    Task<List<BudgetResponse>> GetBudgetsAsync(int month, int year, CancellationToken cancellationToken);
    Task<BudgetResponse> UpdateBudgetAsync(Guid id, UpdateBudgetRequest request, CancellationToken cancellationToken);
    Task DeleteBudgetAsync(Guid id, CancellationToken cancellationToken);
}