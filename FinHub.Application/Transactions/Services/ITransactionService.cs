using FinHub.Application.Common.Dtos;
using FinHub.Application.Transactions.Dtos;

namespace FinHub.Application.Transactions.Services;

public interface ITransactionService
{
    Task<TransactionResponse> CreateTransactionAsync(CreateTransactionRequest request, CancellationToken cancellationToken);
    Task<PaginatedList<TransactionDto>> GetTransactionsAsync(GetTransactionsQuery query, CancellationToken cancellationToken);
    Task<TransactionResponse> UpdateTransactionAsync(Guid id, UpdateTransactionRequest request, CancellationToken cancellationToken);
    Task DeleteTransactionAsync(Guid id, CancellationToken cancellationToken);

}