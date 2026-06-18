using FinHub.Application.Common.Interfaces;
using FinHub.Application.Dashboard.Dtos;
using FinHub.Application.Interfaces.Repositories;
using FinHub.Domain.Enums;

namespace FinHub.Application.Dashboard.Services;

public class DashboardService(
    IAccountRepository accountRepository, 
    ITransactionRepository transactionRepository,
    ICurrentUserService currentUserService) : IDashboardService
{
    public async Task<DashboardSummaryResponse> GetSummaryAsync(CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId == null) throw new UnauthorizedAccessException("User is not authenticated.");

        var totalNetWorth = await accountRepository.GetTotalBalanceByUserAsync(userId.Value, cancellationToken);

        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var monthlySummaries = await transactionRepository.GetMonthlySummariesAsync(userId.Value, startOfMonth, cancellationToken);

        var monthlyIncome = monthlySummaries
            .Where(s => s.Type == TransactionType.Income)
            .Select(s => s.Total)
            .FirstOrDefault();

        var monthlyExpenses = monthlySummaries
            .Where(s => s.Type == TransactionType.Expense)
            .Select(s => s.Total)
            .FirstOrDefault();

        return new DashboardSummaryResponse
        {
            TotalNetWorth = totalNetWorth,
            MonthlyIncome = monthlyIncome,
            MonthlyExpenses = monthlyExpenses
        };
    }
}