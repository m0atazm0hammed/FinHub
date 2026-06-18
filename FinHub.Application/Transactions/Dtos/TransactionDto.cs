namespace FinHub.Application.Transactions.Dtos;
public class TransactionDto
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? TargetAccountId { get; set; }
}