using FinHub.Application.Categories.Dtos;

namespace FinHub.Application.Categories.Services;

public interface ICategoryService
{
    Task<List<CategoryResponse>> GetCategoriesAsync(CancellationToken cancellationToken);
    Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken);
    Task<CategoryResponse> UpdateCategoryAsync(Guid id, UpdateCategoryRequest request, CancellationToken cancellationToken);
    Task DeleteCategoryAsync(Guid id, CancellationToken cancellationToken);
}