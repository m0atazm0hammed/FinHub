using FinHub.Application.Transactions.Dtos;
using FinHub.Domain.Entities;

namespace FinHub.Application.Interfaces.Repositories;

public interface ITransactionRepository
{
    void Add(Transaction transaction);
    void Remove(Transaction transaction);
    Task<Transaction?> GetByIdWithAccountAsync(Guid id, CancellationToken cancellationToken = default);
    Task<decimal> GetTotalSpentForCategoryInPeriodAsync(Guid userId, Guid categoryId, DateTime startDate, DateTime endDate, Guid? excludeTransactionId = null, CancellationToken cancellationToken = default);
    Task<(List<TransactionDto> Items, int TotalCount)> GetPaginatedUserTransactionsAsync(Guid accountId, int pageNumber, int pageSize, DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken = default);
    Task<List<(FinHub.Domain.Enums.TransactionType Type, decimal Total)>> GetMonthlySummariesAsync(Guid userId, DateTime startOfMonth, CancellationToken cancellationToken = default);
    Task<bool> HasTransactionsForAccountAsync(Guid accountId, CancellationToken cancellationToken = default);
}
