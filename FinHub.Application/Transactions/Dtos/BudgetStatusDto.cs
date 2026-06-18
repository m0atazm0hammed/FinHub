namespace FinHub.Application.Transactions.Dtos;

public class BudgetStatusDto
{
    public bool IsLimitExceeded { get; set; }
    public decimal RemainingBudgetForCategory { get; set; }
}