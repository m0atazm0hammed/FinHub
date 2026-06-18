using FinHub.Application.Interfaces.Repositories;
using FinHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinHub.Persistence.Repositories;

public class AccountRepository(ApplicationDbContext context) : IAccountRepository
{
    public async Task<Account?> GetByIdAndUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return await context.Accounts
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId, cancellationToken);
    }

    public async Task<List<Account>> GetAccountsByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await context.Accounts
            .AsNoTracking()
            .Where(a => a.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<decimal> GetTotalBalanceByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await context.Accounts
            .Where(a => a.UserId == userId)
            .SumAsync(a => a.Balance, cancellationToken);
    }

    public void Add(Account account)
    {
        context.Accounts.Add(account);
    }

    public void Remove(Account account)
    {
        context.Accounts.Remove(account);
    }
}
