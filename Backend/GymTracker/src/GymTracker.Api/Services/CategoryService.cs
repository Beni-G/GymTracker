using GymTracker.Api.Contracts.Categories;
using GymTracker.Domain.Entities;
using GymTracker.Domain.Repositories;

namespace GymTracker.Api.Services;

public sealed class CategoryService(ICategoryRepository categoryRepository)
{
    public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync(
        long userId,
        CancellationToken cancellationToken = default)
    {
        var categories = await categoryRepository.GetAllAsync(userId, cancellationToken);
        return categories.Select(x => new CategoryResponse(x.Id, x.Name)).ToList();
    }

    public async Task<CategoryResponse?> GetByIdAsync(
        long userId,
        long id,
        CancellationToken cancellationToken = default)
    {
        var category = await categoryRepository.GetByIdAsync(userId, id, cancellationToken);
        return category is null ? null : new CategoryResponse(category.Id, category.Name);
    }

    public async Task<CategoryResponse> CreateAsync(
        long userId,
        CreateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        if (await categoryRepository.ExistsByNameAsync(userId, request.Name, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"A category with name '{request.Name.Trim()}' already exists.");
        }

        var category = Category.Create(userId, request.Name);
        var createdCategory = await categoryRepository.AddAsync(category, cancellationToken);

        return new CategoryResponse(createdCategory.Id, createdCategory.Name);
    }

    public async Task<CategoryResponse?> UpdateAsync(
        long userId,
        long id,
        UpdateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        var category = await categoryRepository.GetByIdAsync(userId, id, cancellationToken);
        if (category is null)
        {
            return null;
        }

        if (await categoryRepository.ExistsByNameAsync(userId, request.Name, excludeId: id, cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException($"A category with name '{request.Name.Trim()}' already exists.");
        }

        category.Rename(request.Name);
        await categoryRepository.UpdateAsync(category, cancellationToken);

        return new CategoryResponse(category.Id, category.Name);
    }

    public async Task<bool> DeleteAsync(
        long userId,
        long id,
        CancellationToken cancellationToken = default)
    {
        var existing = await categoryRepository.GetByIdAsync(userId, id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        await categoryRepository.DeleteAsync(userId, id, cancellationToken);
        return true;
    }
}