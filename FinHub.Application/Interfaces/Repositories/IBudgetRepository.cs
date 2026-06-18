using FinHub.Application.Budgets.Dtos;
using FinHub.Domain.Entities;

namespace FinHub.Application.Interfaces.Repositories;

public interface IBudgetRepository
{
    Task<Budget?> GetBudgetAsync(Guid categoryId, int month, int year, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid categoryId, int month, int year, CancellationToken cancellationToken = default);
    Task<List<BudgetResponse>> GetBudgetsWithCategoryAsync(Guid userId, int month, int year, CancellationToken cancellationToken = default);
    Task<Budget?> GetByIdAndUserWithCategoryAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    Task<Budget?> GetByIdAndUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    void Add(Budget budget);
    void Remove(Budget budget);
}
