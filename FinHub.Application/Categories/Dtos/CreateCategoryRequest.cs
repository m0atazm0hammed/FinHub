using FinHub.Domain.Enums;

namespace FinHub.Application.Categories.Dtos;

public class CreateCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
}