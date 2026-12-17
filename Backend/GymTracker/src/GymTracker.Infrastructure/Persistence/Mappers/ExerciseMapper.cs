using GymTracker.Domain.Entities;
using GymTracker.Infrastructure.Persistence.Entities;

namespace GymTracker.Infrastructure.Persistence.Mappers;

internal static class ExerciseMapper
{
    public static Exercise ToDomain(this ExerciseEntity entity)
    {
        return Exercise.Reconstitute(
            entity.Id,
            entity.UserId,
            entity.Name,
            entity.CategoryId,
            entity.TrackingType,
            entity.DefaultNotes);
    }

    public static ExerciseEntity ToEntity(this Exercise domain)
    {
        return new ExerciseEntity
        {
            Id = domain.Id,
            UserId = domain.UserId,
            Name = domain.Name,
            CategoryId = domain.CategoryId,
            TrackingType = domain.TrackingType,
            DefaultNotes = domain.DefaultNotes
        };
    }
}