using FinHub.Application.Accounts.Dtos;

namespace FinHub.Application.Accounts.Services;

public interface IAccountService
{
    Task<List<AccountResponse>> GetUserAccountsAsync(CancellationToken cancellationToken);
    Task<AccountResponse> CreateAccountAsync(CreateAccountRequest request, CancellationToken cancellationToken);
    Task<AccountResponse> UpdateAccountAsync(Guid id, UpdateAccountRequest request, CancellationToken cancellationToken);
    Task DeleteAccountAsync(Guid id, CancellationToken cancellationToken);
}