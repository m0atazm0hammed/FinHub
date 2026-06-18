using FinHub.Application.Accounts.Dtos;
using FinHub.Application.Accounts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinHub.API.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountsController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpGet]
    public async Task<ActionResult<List<AccountResponse>>> GetAccounts(CancellationToken cancellationToken)
    {
        var accounts = await _accountService.GetUserAccountsAsync(cancellationToken);
        return Ok(accounts);
    }

    [HttpPost]
    public async Task<ActionResult<AccountResponse>> CreateAccount([FromBody] CreateAccountRequest request, CancellationToken cancellationToken)
    {
        var response = await _accountService.CreateAccountAsync(request, cancellationToken);
        return StatusCode(201, response);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AccountResponse>> UpdateAccount(Guid id, [FromBody] UpdateAccountRequest request, CancellationToken cancellationToken)
    {
        var response = await _accountService.UpdateAccountAsync(id, request, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAccount(Guid id, CancellationToken cancellationToken)
    {
        await _accountService.DeleteAccountAsync(id, cancellationToken);
        return NoContent();
    }
}