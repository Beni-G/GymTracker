using GymTracker.Domain.Entities;
using GymTracker.Infrastructure.Persistence.Entities;

namespace GymTracker.Infrastructure.Persistence.Mappers;

internal static class CategoryMapper
{
    public static Category ToDomain(this CategoryEntity entity)
    {
        return Category.Reconstitute(entity.Id, entity.UserId, entity.Name);
    }

    public static CategoryEntity ToEntity(this Category domain)
    {
        return new CategoryEntity
        {
            Id = domain.Id,
            UserId = domain.UserId,
            Name = domain.Name
        };
    }
}