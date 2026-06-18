using FinHub.Application.Common.Dtos;
using FinHub.Application.Transactions.Dtos;
using FinHub.Application.Transactions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinHub.API.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class TransactionsController(ITransactionService transactionService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<TransactionResponse>> Create([FromBody] CreateTransactionRequest request, CancellationToken cancellationToken)
    {
        var response = await transactionService.CreateTransactionAsync(request, cancellationToken);

        return StatusCode(201, response);
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedList<TransactionDto>>> GetTransactions(
    [FromQuery] GetTransactionsQuery query,
    CancellationToken cancellationToken)
    {
        var response = await transactionService.GetTransactionsAsync(query, cancellationToken);
        return Ok(response);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TransactionResponse>> UpdateTransaction(Guid id, [FromBody] UpdateTransactionRequest request, CancellationToken cancellationToken)
    {
        var response = await transactionService.UpdateTransactionAsync(id, request, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteTransaction(Guid id, CancellationToken cancellationToken)
    {
        await transactionService.DeleteTransactionAsync(id, cancellationToken);
        return NoContent();
    }
}