using FinHub.Application.Budgets.Dtos;
using FinHub.Application.Budgets.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinHub.API.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class BudgetsController : ControllerBase
{
    private readonly IBudgetService _budgetService;

    public BudgetsController(IBudgetService budgetService)
    {
        _budgetService = budgetService;
    }

    [HttpPost]
    public async Task<ActionResult<BudgetResponse>> CreateBudget([FromBody] CreateBudgetRequest request, CancellationToken cancellationToken)
    {
        var response = await _budgetService.CreateBudgetAsync(request, cancellationToken);
        return StatusCode(201, response);
    }

    [HttpGet]
    public async Task<ActionResult<List<BudgetResponse>>> GetBudgets(
        [FromQuery] int month,
        [FromQuery] int year,
        CancellationToken cancellationToken)
    {
        if (month == 0) month = DateTime.UtcNow.Month;
        if (year == 0) year = DateTime.UtcNow.Year;

        var budgets = await _budgetService.GetBudgetsAsync(month, year, cancellationToken);
        return Ok(budgets);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<BudgetResponse>> UpdateBudget(Guid id, [FromBody] UpdateBudgetRequest request, CancellationToken cancellationToken)
    {
        var response = await _budgetService.UpdateBudgetAsync(id, request, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteBudget(Guid id, CancellationToken cancellationToken)
    {
        await _budgetService.DeleteBudgetAsync(id, cancellationToken);
        return NoContent();
    }
}