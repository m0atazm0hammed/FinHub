using FinHub.Domain.Enums;

namespace FinHub.Application.Transactions.Dtos;

public record CreateTransactionRequest(
    Guid AccountId,
    Guid? TargetAccountId,
    Guid? CategoryId,
    decimal Amount,
    TransactionType Type,
    string Description,
    DateTime TransactionDate
);