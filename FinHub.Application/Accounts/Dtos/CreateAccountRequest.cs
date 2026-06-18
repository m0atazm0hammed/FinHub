using FinHub.Domain.Enums;

namespace FinHub.Application.Accounts.Dtos;

public record CreateAccountRequest(
    string Name,
    AccountType Type,
    decimal StartingBalance
);