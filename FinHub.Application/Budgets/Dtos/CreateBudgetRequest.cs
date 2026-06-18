namespace FinHub.Application.Budgets.Dtos;

public class CreateBudgetRequest
{
    public Guid CategoryId { get; set; }
    public decimal AmountLimit { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
}