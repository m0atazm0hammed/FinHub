using FinHub.Application.Common.Dtos;
using FinHub.Application.Common.Interfaces;
using FinHub.Application.Interfaces.Repositories;
using FinHub.Application.Transactions.Dtos;
using FinHub.Domain.Entities;
using FinHub.Domain.Enums;
using FluentValidation;

namespace FinHub.Application.Transactions.Services;

public class TransactionService(
    IUnitOfWork unitOfWork,
    IAccountRepository accountRepository,
    ITransactionRepository transactionRepository,
    IBudgetRepository budgetRepository,
    IValidator<CreateTransactionRequest> createValidator,
    IValidator<UpdateTransactionRequest> updateValidator, 
    ICurrentUserService currentUserService) : ITransactionService
{
    public async Task<TransactionResponse> CreateTransactionAsync(CreateTransactionRequest request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId == null) throw new UnauthorizedAccessException("User is not authenticated.");

        var validationResult = await createValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var sourceAccount = await accountRepository.GetByIdAndUserAsync(request.AccountId, userId.Value, cancellationToken);

        if (sourceAccount == null)
        {
            throw new KeyNotFoundException($"Source account with ID {request.AccountId} was not found or access denied.");
        }

        var transaction = new Transaction
        {
            AccountId = request.AccountId,
            TargetAccountId = request.TargetAccountId,
            Amount = request.Amount,
            Type = request.Type,
            Description = request.Description,
            TransactionDate = request.TransactionDate,
            CategoryId = request.CategoryId
        };

        switch (transaction.Type)
        {
            case TransactionType.Expense:
                sourceAccount.Debit(transaction.Amount);
                break;
            case TransactionType.Income:
                sourceAccount.Credit(transaction.Amount);
                break;
            case TransactionType.Transfer:
                if (!request.TargetAccountId.HasValue || request.TargetAccountId == Guid.Empty)
                {
                    throw new ArgumentException("A target account must be specified for transfer operations.");
                }

                if (request.AccountId == request.TargetAccountId)
                {
                    throw new ArgumentException("Source and target accounts cannot be identical.");
                }

                var targetAccount = await accountRepository.GetByIdAndUserAsync(request.TargetAccountId.Value, userId.Value, cancellationToken);

                if (targetAccount == null)
                {
                    throw new KeyNotFoundException($"Target account with ID {request.TargetAccountId} was not found or access denied.");
                }

                sourceAccount.Debit(transaction.Amount);
                targetAccount.Credit(transaction.Amount);
                break;
        }

        var budgetStatus = new BudgetStatusDto { IsLimitExceeded = false, RemainingBudgetForCategory = 0.00m };
        if (transaction.Type == TransactionType.Expense && transaction.CategoryId.HasValue)
        {
            int currentMonth = transaction.TransactionDate.Month;
            int currentYear = transaction.TransactionDate.Year;

            var budget = await budgetRepository.GetBudgetAsync(transaction.CategoryId.Value, currentMonth, currentYear, cancellationToken);

            if (budget != null)
            {
                var startOfMonth = new DateTime(currentYear, currentMonth, 1, 0, 0, 0, DateTimeKind.Utc);
                var endOfMonth = startOfMonth.AddMonths(1);

                var totalSpentThisMonth = await transactionRepository.GetTotalSpentForCategoryInPeriodAsync(
                    userId.Value, transaction.CategoryId.Value, startOfMonth, endOfMonth, null, cancellationToken);
                
                var projectedTotal = totalSpentThisMonth + transaction.Amount;

                budgetStatus.RemainingBudgetForCategory = budget.AmountLimit - projectedTotal;
                budgetStatus.IsLimitExceeded = projectedTotal > budget.AmountLimit;
            }
        }

        transactionRepository.Add(transaction);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new TransactionResponse
        {
            TransactionId = transaction.Id,
            AccountId = transaction.AccountId,
            Amount = transaction.Amount,
            Type = transaction.Type.ToString(),
            NewAccountBalance = sourceAccount.Balance, 
            BudgetStatus = budgetStatus
        };
    }
    public async Task<PaginatedList<TransactionDto>> GetTransactionsAsync(GetTransactionsQuery query, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId == null) throw new UnauthorizedAccessException("User is not authenticated.");

        var account = await accountRepository.GetByIdAndUserAsync(query.AccountId, userId.Value, cancellationToken);

        if (account == null)
        {
            throw new KeyNotFoundException($"Account {query.AccountId} not found or you do not have permission to view it.");
        }

        var (items, totalCount) = await transactionRepository.GetPaginatedUserTransactionsAsync(
            query.AccountId, query.PageNumber, query.PageSize, query.StartDate, query.EndDate, cancellationToken);

        return new PaginatedList<TransactionDto>(items, totalCount, query.PageNumber, query.PageSize);
    }
    public async Task<TransactionResponse> UpdateTransactionAsync(Guid id, UpdateTransactionRequest request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId == null) throw new UnauthorizedAccessException("User is not authenticated.");

        var validationResult = await updateValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid) throw new ValidationException(validationResult.Errors);

        var transaction = await transactionRepository.GetByIdWithAccountAsync(id, cancellationToken);

        if (transaction == null) throw new KeyNotFoundException($"Transaction {id} not found.");
        if (transaction.Account.UserId != userId) throw new UnauthorizedAccessException("Permission denied.");

        switch (transaction.Type)
        {
            case TransactionType.Expense:
                transaction.Account.Credit(transaction.Amount);
                break;
            case TransactionType.Income:
                transaction.Account.Debit(transaction.Amount);
                break;
            case TransactionType.Transfer when transaction.TargetAccountId.HasValue:
                var oldTarget = await accountRepository.GetByIdAndUserAsync(transaction.TargetAccountId.Value, userId.Value, cancellationToken);
                if (oldTarget == null)
                {
                    throw new KeyNotFoundException("The target account for this transfer no longer exists.");
                }
                
                transaction.Account.Credit(transaction.Amount);
                oldTarget.Debit(transaction.Amount);
                break;
        }

        transaction.AccountId = request.AccountId;
        transaction.TargetAccountId = request.TargetAccountId;
        transaction.CategoryId = request.CategoryId;
        transaction.Amount = request.Amount;
        transaction.Type = request.Type;
        transaction.Description = request.Description;
        transaction.TransactionDate = request.TransactionDate;

        var newSourceAccount = await accountRepository.GetByIdAndUserAsync(request.AccountId, userId.Value, cancellationToken);
        if (newSourceAccount == null)
            throw new KeyNotFoundException("New source account is invalid.");

        switch (request.Type)
        {
            case TransactionType.Expense:
                newSourceAccount.Debit(request.Amount);
                break;
            case TransactionType.Income:
                newSourceAccount.Credit(request.Amount);
                break;
            case TransactionType.Transfer:
                if (!request.TargetAccountId.HasValue) throw new ArgumentException("Transfers require a target account.");
                if (request.AccountId == request.TargetAccountId) throw new ArgumentException("Cannot transfer to the same account.");

                var newTargetAccount = await accountRepository.GetByIdAndUserAsync(request.TargetAccountId.Value, userId.Value, cancellationToken);
                if (newTargetAccount == null)
                    throw new KeyNotFoundException("Target account is invalid.");

                newSourceAccount.Debit(request.Amount);
                newTargetAccount.Credit(request.Amount);
                break;
        }

        var budgetStatus = new BudgetStatusDto { IsLimitExceeded = false, RemainingBudgetForCategory = 0.00m };
        if (request.Type == TransactionType.Expense && request.CategoryId.HasValue)
        {
            int currentMonth = request.TransactionDate.Month;
            int currentYear = request.TransactionDate.Year;

            var budget = await budgetRepository.GetBudgetAsync(request.CategoryId.Value, currentMonth, currentYear, cancellationToken);

            if (budget != null)
            {
                var startOfMonth = new DateTime(currentYear, currentMonth, 1, 0, 0, 0, DateTimeKind.Utc);
                var endOfMonth = startOfMonth.AddMonths(1);

                var totalSpentThisMonth = await transactionRepository.GetTotalSpentForCategoryInPeriodAsync(
                    userId.Value, request.CategoryId.Value, startOfMonth, endOfMonth, transaction.Id, cancellationToken);
                
                var projectedTotal = totalSpentThisMonth + request.Amount;

                budgetStatus.RemainingBudgetForCategory = budget.AmountLimit - projectedTotal;
                budgetStatus.IsLimitExceeded = projectedTotal > budget.AmountLimit;
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new TransactionResponse
        {
            TransactionId = transaction.Id,
            AccountId = transaction.AccountId,
            Amount = transaction.Amount,
            Type = transaction.Type.ToString(),
            NewAccountBalance = newSourceAccount.Balance,
            BudgetStatus = budgetStatus
        };
    }
    public async Task DeleteTransactionAsync(Guid id, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId == null) throw new UnauthorizedAccessException("User is not authenticated.");

        var transaction = await transactionRepository.GetByIdWithAccountAsync(id, cancellationToken);

        if (transaction == null)
            throw new KeyNotFoundException($"Transaction with ID {id} was not found.");

        if (transaction.Account.UserId != userId)
            throw new UnauthorizedAccessException("You do not have permission to modify this transaction.");

        switch (transaction.Type)
        {
            case TransactionType.Expense:
                transaction.Account.Credit(transaction.Amount); 
                break;
            case TransactionType.Income:
                transaction.Account.Debit(transaction.Amount); 
                break;
            case TransactionType.Transfer:
                if (!transaction.TargetAccountId.HasValue)
                    throw new InvalidOperationException("Transfer transaction is missing a target account.");

                var targetAccount = await accountRepository.GetByIdAndUserAsync(transaction.TargetAccountId.Value, userId.Value, cancellationToken);

                if (targetAccount == null)
                    throw new KeyNotFoundException("The target account for this transfer no longer exists or access denied.");

                transaction.Account.Credit(transaction.Amount); 
                targetAccount.Debit(transaction.Amount);       
                break;
        }

        transactionRepository.Remove(transaction);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}