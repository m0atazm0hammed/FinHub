using FinHub.Application.Categories.Dtos;
using FinHub.Domain.Entities;

namespace FinHub.Application.Interfaces.Repositories;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAndUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    Task<Category?> GetActiveCategoryByIdAndUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    Task<List<CategoryResponse>> GetActiveCategoriesByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> ActiveCategoryExistsWithNameAsync(Guid userId, string name, CancellationToken cancellationToken = default);
    Task<bool> ActiveCategoryExistsWithNameExcludingIdAsync(Guid userId, string name, Guid excludeId, CancellationToken cancellationToken = default);
    void Add(Category category);
}
