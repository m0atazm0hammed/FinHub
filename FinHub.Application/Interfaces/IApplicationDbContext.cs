using FinHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinHub.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Account> Accounts { get; }
    DbSet<Category> Categories { get; }
    DbSet<Transaction> Transactions { get; }
    DbSet<Budget> Budgets { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}