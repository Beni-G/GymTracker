using GymTracker.Domain.Entities;
using GymTracker.Infrastructure.Persistence.Entities;

namespace GymTracker.Infrastructure.Persistence.Mappers;

internal static class WorkoutSessionMapper
{
    public static WorkoutSession ToDomain(this WorkoutSessionEntity entity)
    {
        var sets = entity.Sets
            .OrderBy(x => x.SetNumber)
            .Select(x => WorkoutSet.Reconstitute(
                x.Id,
                x.WorkoutSessionId,
                x.ExerciseId,
                x.SetNumber,
                x.WeightKg,
                x.Reps,
                x.DurationSeconds,
                x.Notes));

        return WorkoutSession.Reconstitute(
            entity.Id,
            entity.UserId,
            entity.WorkoutDate,
            entity.RoutineId,
            entity.Notes,
            sets);
    }

    public static WorkoutSessionEntity ToEntity(this WorkoutSession domain)
    {
        return new WorkoutSessionEntity
        {
            Id = domain.Id,
            UserId = domain.UserId,
            WorkoutDate = domain.WorkoutDate,
            RoutineId = domain.RoutineId,
            Notes = domain.Notes,
            Sets =
            [
                .. domain.Sets.Select(x => x.ToEntity(domain.Id))
            ]
        };
    }

    public static WorkoutSetEntity ToEntity(this WorkoutSet domain, long workoutSessionId)
    {
        return new WorkoutSetEntity
        {
            Id = domain.Id,
            WorkoutSessionId = workoutSessionId,
            ExerciseId = domain.ExerciseId,
            SetNumber = domain.SetNumber,
            WeightKg = domain.WeightKg,
            Reps = domain.Reps,
            DurationSeconds = domain.DurationSeconds,
            Notes = domain.Notes
        };
    }
}