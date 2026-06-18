namespace FinHub.Application.Transactions.Dtos;

public class TransactionResponse
{
    public Guid TransactionId { get; set; }
    public Guid AccountId { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty;
    public decimal NewAccountBalance { get; set; }
    public BudgetStatusDto BudgetStatus { get; set; } = new();
}