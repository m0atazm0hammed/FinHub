namespace FinHub.Application.Budgets.Dtos;

public class BudgetResponse
{
    public Guid BudgetId { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal AmountLimit { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
}