using GymTracker.Domain.Entities;
using GymTracker.Domain.Repositories;
using GymTracker.Infrastructure.Persistence.Mappers;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Infrastructure.Persistence.Repositories;

public sealed class CategoryRepository(GymTrackerDbContext dbContext) : ICategoryRepository
{
    public async Task<Category?> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == userId && x.Id == id, cancellationToken);

        return entity?.ToDomain();
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync(long userId, CancellationToken cancellationToken = default)
    {
        var entities = await dbContext.Categories
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return [.. entities.Select(x => x.ToDomain())];
    }

    public async Task<bool> ExistsByNameAsync(
        long userId,
        string name,
        long? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = name.Trim().ToLower();

        return await dbContext.Categories
            .AsNoTracking()
            .AnyAsync(
                x => x.UserId == userId
                     && x.Name.ToLower() == normalized
                     && (!excludeId.HasValue || x.Id != excludeId.Value),
                cancellationToken);
    }

    public async Task<Category> AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        var entity = category.ToEntity();
        await dbContext.Categories.AddAsync(entity, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return entity.ToDomain();
    }

    public async Task UpdateAsync(Category category, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Categories
            .FirstOrDefaultAsync(x => x.UserId == category.UserId && x.Id == category.Id, cancellationToken)
            ?? throw new InvalidOperationException(
                $"Category with ID {category.Id} for user {category.UserId} was not found.");

        entity.Name = category.Name;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        await dbContext.Categories
            .Where(x => x.UserId == userId && x.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
    }
}