namespace FinHub.Application.Categories.Dtos;

public class CategoryResponse
{
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
}