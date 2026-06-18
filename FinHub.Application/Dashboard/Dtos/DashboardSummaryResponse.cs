namespace FinHub.Application.Dashboard.Dtos;

public class DashboardSummaryResponse
{
    public decimal TotalNetWorth { get; set; }
    public decimal MonthlyIncome { get; set; }
    public decimal MonthlyExpenses { get; set; }
    public decimal NetSavingsThisMonth => MonthlyIncome - MonthlyExpenses;
}