namespace FinHub.Application.Accounts.Dtos;

public class AccountResponse
{
    public Guid AccountId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public decimal Balance { get; set; }
}