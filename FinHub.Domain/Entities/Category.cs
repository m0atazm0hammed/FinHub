using FinHub.Domain.Enums;

namespace FinHub.Domain.Entities;

public class Category
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? UserId { get; set; } 
    public string Name { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
    public bool IsDeleted { get; set; } = false;
}