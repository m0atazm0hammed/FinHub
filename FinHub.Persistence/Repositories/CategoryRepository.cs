using FinHub.Application.Categories.Dtos;
using FinHub.Application.Interfaces.Repositories;
using FinHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinHub.Persistence.Repositories;

public class CategoryRepository(ApplicationDbContext context) : ICategoryRepository
{
    public async Task<Category?> GetByIdAndUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return await context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId, cancellationToken);
    }

    public async Task<Category?> GetActiveCategoryByIdAndUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return await context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId && !c.IsDeleted, cancellationToken);
    }

    public async Task<List<CategoryResponse>> GetActiveCategoriesByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await context.Categories
            .AsNoTracking()
            .Where(c => c.UserId == userId && !c.IsDeleted)
            .Select(c => new CategoryResponse
            {
                CategoryId = c.Id,
                Name = c.Name,
                Type = c.Type.ToString()
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ActiveCategoryExistsWithNameAsync(Guid userId, string name, CancellationToken cancellationToken = default)
    {
        return await context.Categories
            .AnyAsync(c => c.UserId == userId && c.Name.ToLower() == name.ToLower() && !c.IsDeleted, cancellationToken);
    }

    public async Task<bool> ActiveCategoryExistsWithNameExcludingIdAsync(Guid userId, string name, Guid excludeId, CancellationToken cancellationToken = default)
    {
        return await context.Categories
            .AnyAsync(c => c.UserId == userId && c.Name.ToLower() == name.ToLower() && c.Id != excludeId && !c.IsDeleted, cancellationToken);
    }

    public void Add(Category category)
    {
        context.Categories.Add(category);
    }
}
