using FinHub.Application.Accounts.Dtos;
using FinHub.Application.Common.Interfaces;
using FinHub.Application.Interfaces.Repositories;
using FinHub.Domain.Entities;
using FluentValidation;

namespace FinHub.Application.Accounts.Services;

public class AccountService(
    IUnitOfWork unitOfWork,
    IAccountRepository accountRepository,
    ITransactionRepository transactionRepository,
    ICurrentUserService currentUserService,
    IValidator<CreateAccountRequest> createValidator,
    IValidator<UpdateAccountRequest> updateValidator) : IAccountService
{
    public async Task<List<AccountResponse>> GetUserAccountsAsync(CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId == null)
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        var accounts = await accountRepository.GetAccountsByUserAsync(userId.Value, cancellationToken);
        
        return accounts.Select(a => new AccountResponse
        {
            AccountId = a.Id,
            Name = a.Name,
            Type = a.Type.ToString(),
            Balance = a.Balance
        }).ToList();
    }

    public async Task<AccountResponse> CreateAccountAsync(CreateAccountRequest request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId == null) throw new UnauthorizedAccessException("User is not authenticated.");

        var validationResult = await createValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid) throw new ValidationException(validationResult.Errors);

        var account = new Account
        {
            UserId = userId.Value,
            Name = request.Name,
            Type = request.Type,
            Balance = request.StartingBalance
        };

        accountRepository.Add(account);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AccountResponse
        {
            AccountId = account.Id,
            Name = account.Name,
            Type = account.Type.ToString(),
            Balance = account.Balance
        };
    }

    public async Task<AccountResponse> UpdateAccountAsync(Guid id, UpdateAccountRequest request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId == null) throw new UnauthorizedAccessException("User is not authenticated.");

        var validationResult = await updateValidator.ValidateAsync(request, cancellationToken); 
        if (!validationResult.IsValid) throw new ValidationException(validationResult.Errors);

        var account = await accountRepository.GetByIdAndUserAsync(id, userId.Value, cancellationToken);
        if (account == null) throw new KeyNotFoundException("Account not found.");

        account.Name = request.Name;
        account.Type = request.Type;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AccountResponse { AccountId = account.Id, Name = account.Name, Type = account.Type.ToString(), Balance = account.Balance };
    }

    public async Task DeleteAccountAsync(Guid id, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId == null) throw new UnauthorizedAccessException("User is not authenticated.");

        var account = await accountRepository.GetByIdAndUserAsync(id, userId.Value, cancellationToken);
        if (account == null) throw new KeyNotFoundException("Account not found.");

        var hasTransactions = await transactionRepository.HasTransactionsForAccountAsync(id, cancellationToken);
        if (hasTransactions)
        {
            throw new InvalidOperationException("Cannot delete an account that contains transaction history.");
        }

        accountRepository.Remove(account);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}