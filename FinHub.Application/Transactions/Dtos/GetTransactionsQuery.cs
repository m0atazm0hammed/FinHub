namespace FinHub.Application.Transactions.Dtos;

public class GetTransactionsQuery
{
    public Guid AccountId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}