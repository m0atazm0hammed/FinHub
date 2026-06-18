using FinHub.Application.Dashboard.Dtos;

namespace FinHub.Application.Dashboard.Services;

public interface IDashboardService
{
    Task<DashboardSummaryResponse> GetSummaryAsync(CancellationToken cancellationToken);
}