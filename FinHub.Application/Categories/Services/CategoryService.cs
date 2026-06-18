using FinHub.Application.Categories.Dtos;
using FinHub.Application.Common.Interfaces;
using FinHub.Application.Interfaces.Repositories;
using FinHub.Domain.Entities;
using FluentValidation;

namespace FinHub.Application.Categories.Services;

public class CategoryService(
    IUnitOfWork unitOfWork,
    ICategoryRepository categoryRepository,
    ICurrentUserService currentUserService,
    IValidator<CreateCategoryRequest> createValidator,
    IValidator<UpdateCategoryRequest> updateValidator) : ICategoryService
{
    public async Task<List<CategoryResponse>> GetCategoriesAsync(CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId == null) throw new UnauthorizedAccessException("User is not authenticated.");

        return await categoryRepository.GetActiveCategoriesByUserAsync(userId.Value, cancellationToken);
    }
    
    public async Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId == null) throw new UnauthorizedAccessException("User is not authenticated.");

        var validationResult = await createValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid) throw new ValidationException(validationResult.Errors);

        var exists = await categoryRepository.ActiveCategoryExistsWithNameAsync(userId.Value, request.Name, cancellationToken);

        if (exists)
        {
            throw new ArgumentException($"An active category named '{request.Name}' already exists.");
        }

        var category = new Category
        {
            UserId = userId.Value,
            Name = request.Name,
            Type = request.Type,
            IsDeleted = false
        };

        categoryRepository.Add(category);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CategoryResponse
        {
            CategoryId = category.Id,
            Name = category.Name,
            Type = category.Type.ToString()
        };
    }

    public async Task<CategoryResponse> UpdateCategoryAsync(Guid id, UpdateCategoryRequest request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId == null) throw new UnauthorizedAccessException("User is not authenticated.");

        var validationResult = await updateValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid) throw new ValidationException(validationResult.Errors);

        var category = await categoryRepository.GetActiveCategoryByIdAndUserAsync(id, userId.Value, cancellationToken);
        if (category == null) throw new KeyNotFoundException("Category not found.");

        var exists = await categoryRepository.ActiveCategoryExistsWithNameExcludingIdAsync(userId.Value, request.Name, id, cancellationToken);
        if (exists) throw new ArgumentException($"An active category named '{request.Name}' already exists.");

        category.Name = request.Name;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CategoryResponse { CategoryId = category.Id, Name = category.Name, Type = category.Type.ToString() };
    }

    public async Task DeleteCategoryAsync(Guid id, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;
        if (userId == null) throw new UnauthorizedAccessException("User is not authenticated.");

        var category = await categoryRepository.GetByIdAndUserAsync(id, userId.Value, cancellationToken);

        if (category == null)
            throw new KeyNotFoundException("Category not found or you do not have permission to modify it.");

        if (category.IsDeleted)
            return;

        category.IsDeleted = true;
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}