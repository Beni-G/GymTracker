using GymTracker.Domain.Entities;

namespace GymTracker.Domain.Repositories;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Category>> GetAllAsync(long userId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(long userId, string name, long? excludeId = null, CancellationToken cancellationToken = default);
    Task<Category> AddAsync(Category category, CancellationToken cancellationToken = default);
    Task UpdateAsync(Category category, CancellationToken cancellationToken = default);
    Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default);
}