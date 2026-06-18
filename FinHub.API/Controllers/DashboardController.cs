using FinHub.Application.Dashboard.Dtos;
using FinHub.Application.Dashboard.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinHub.API.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class DashboardController(IDashboardService dashboardService) : ControllerBase
{

    [HttpGet("summary")]
    public async Task<ActionResult<DashboardSummaryResponse>> GetSummary(CancellationToken cancellationToken)
    {
        var summary = await dashboardService.GetSummaryAsync(cancellationToken);
        return Ok(summary);
    }
}