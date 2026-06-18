using System.ComponentModel.DataAnnotations;
using FinHub.Domain.Enums;

namespace FinHub.Domain.Entities;

public class Account
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public AccountType Type { get; set; }
    
    [ConcurrencyCheck]
    public decimal Balance { get; set; }

    public void Debit(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be positive", nameof(amount));
        Balance -= amount;
    }

    public void Credit(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be positive", nameof(amount));
        Balance += amount;
    }
}