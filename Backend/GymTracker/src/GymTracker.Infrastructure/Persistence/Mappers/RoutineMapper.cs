using GymTracker.Domain.Entities;
using GymTracker.Infrastructure.Persistence.Entities;

namespace GymTracker.Infrastructure.Persistence.Mappers;

internal static class RoutineMapper
{
    public static Routine ToDomain(this RoutineEntity entity)
    {
        var items = entity.Items
            .OrderBy(x => x.Order)
            .Select(x => RoutineItem.Reconstitute(
                x.Id,
                x.RoutineId,
                x.ExerciseId,
                x.Order,
                x.TargetSets,
                x.TargetWeightKg,
                x.TargetReps,
                x.TargetDurationSeconds));

        return Routine.Reconstitute(
            entity.Id,
            entity.UserId,
            entity.Name,
            entity.IsArchived,
            items);
    }

    public static RoutineEntity ToEntity(this Routine domain)
    {
        return new RoutineEntity
        {
            Id = domain.Id,
            UserId = domain.UserId,
            Name = domain.Name,
            IsArchived = domain.IsArchived,
            Items =
            [
                .. domain.Items.Select(x => x.ToEntity(domain.Id))
            ]
        };
    }

    public static RoutineItemEntity ToEntity(this RoutineItem domain, long routineId)
    {
        return new RoutineItemEntity
        {
            Id = domain.Id,
            RoutineId = routineId,
            ExerciseId = domain.ExerciseId,
            Order = domain.Order,
            TargetSets = domain.TargetSets,
            TargetWeightKg = domain.TargetWeightKg,
            TargetReps = domain.TargetReps,
            TargetDurationSeconds = domain.TargetDurationSeconds
        };
    }
}