using FinHub.Domain.Enums;

namespace FinHub.Application.Accounts.Dtos;

public record UpdateAccountRequest(
    string Name,
    AccountType Type
);