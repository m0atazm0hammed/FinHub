using FinHub.Application.Interfaces.Repositories;
using FinHub.Application.Transactions.Dtos;
using FinHub.Domain.Entities;
using FinHub.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FinHub.Persistence.Repositories;

public class TransactionRepository(ApplicationDbContext context) : ITransactionRepository
{
    public void Add(Transaction transaction)
    {
        context.Transactions.Add(transaction);
    }

    public void Remove(Transaction transaction)
    {
        context.Transactions.Remove(transaction);
    }

    public async Task<Transaction?> GetByIdWithAccountAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Transactions
            .Include(t => t.Account)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<decimal> GetTotalSpentForCategoryInPeriodAsync(Guid userId, Guid categoryId, DateTime startDate, DateTime endDate, Guid? excludeTransactionId = null, CancellationToken cancellationToken = default)
    {
        var query = context.Transactions
            .Where(t => t.Account.UserId == userId
                     && t.CategoryId == categoryId
                     && t.Type == TransactionType.Expense
                     && t.TransactionDate >= startDate
                     && t.TransactionDate < endDate);

        if (excludeTransactionId.HasValue)
        {
            query = query.Where(t => t.Id != excludeTransactionId.Value);
        }

        return await query.SumAsync(t => t.Amount, cancellationToken);
    }

    public async Task<(List<TransactionDto> Items, int TotalCount)> GetPaginatedUserTransactionsAsync(Guid accountId, int pageNumber, int pageSize, DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken = default)
    {
        var queryable = context.Transactions
            .AsNoTracking()
            .Where(t => t.AccountId == accountId);

        if (startDate.HasValue)
            queryable = queryable.Where(t => t.TransactionDate >= startDate.Value);

        if (endDate.HasValue)
            queryable = queryable.Where(t => t.TransactionDate <= endDate.Value);

        var totalCount = await queryable.CountAsync(cancellationToken);

        var items = await queryable
            .OrderByDescending(t => t.TransactionDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TransactionDto
            {
                Id = t.Id,
                Amount = t.Amount,
                Type = t.Type.ToString(),
                Description = t.Description,
                TransactionDate = t.TransactionDate,
                CategoryId = t.CategoryId,
                TargetAccountId = t.TargetAccountId
            })
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<List<(TransactionType Type, decimal Total)>> GetMonthlySummariesAsync(Guid userId, DateTime startOfMonth, CancellationToken cancellationToken = default)
    {
        var results = await context.Transactions
            .Where(t => t.Account.UserId == userId && t.TransactionDate >= startOfMonth)
            .GroupBy(t => t.Type)
            .Select(g => new { Type = g.Key, Total = g.Sum(t => t.Amount) })
            .ToListAsync(cancellationToken);

        return results.Select(r => (r.Type, r.Total)).ToList();
    }

    public async Task<bool> HasTransactionsForAccountAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        return await context.Transactions
            .AnyAsync(t => t.AccountId == accountId || t.TargetAccountId == accountId, cancellationToken);
    }
}
