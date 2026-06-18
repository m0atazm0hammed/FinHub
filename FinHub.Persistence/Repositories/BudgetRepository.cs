using FinHub.Application.Budgets.Dtos;
using FinHub.Application.Interfaces.Repositories;
using FinHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinHub.Persistence.Repositories;

public class BudgetRepository(ApplicationDbContext context) : IBudgetRepository
{
    public async Task<Budget?> GetBudgetAsync(Guid categoryId, int month, int year, CancellationToken cancellationToken = default)
    {
        return await context.Budgets
            .FirstOrDefaultAsync(b => b.CategoryId == categoryId && b.Month == month && b.Year == year, cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid categoryId, int month, int year, CancellationToken cancellationToken = default)
    {
        return await context.Budgets
            .AnyAsync(b => b.CategoryId == categoryId && b.Month == month && b.Year == year, cancellationToken);
    }

    public async Task<List<BudgetResponse>> GetBudgetsWithCategoryAsync(Guid userId, int month, int year, CancellationToken cancellationToken = default)
    {
        return await context.Budgets
            .AsNoTracking()
            .Where(b => b.UserId == userId && b.Month == month && b.Year == year)
            .Join(context.Categories,
                  budget => budget.CategoryId,
                  category => category.Id,
                  (budget, category) => new BudgetResponse
                  {
                      BudgetId = budget.Id,
                      CategoryId = budget.CategoryId,
                      CategoryName = category.Name,
                      AmountLimit = budget.AmountLimit,
                      Month = budget.Month,
                      Year = budget.Year
                  })
            .ToListAsync(cancellationToken);
    }

    public async Task<Budget?> GetByIdAndUserWithCategoryAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return await context.Budgets
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId, cancellationToken);
    }

    public async Task<Budget?> GetByIdAndUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return await context.Budgets
            .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId, cancellationToken);
    }

    public void Add(Budget budget)
    {
        context.Budgets.Add(budget);
    }

    public void Remove(Budget budget)
    {
        context.Budgets.Remove(budget);
    }
}
