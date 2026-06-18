using FinHub.Domain.Entities;

namespace FinHub.Application.Interfaces.Repositories;

public interface IAccountRepository
{
    Task<Account?> GetByIdAndUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    Task<List<Account>> GetAccountsByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<decimal> GetTotalBalanceByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    void Add(Account account);
    void Remove(Account account);
}
