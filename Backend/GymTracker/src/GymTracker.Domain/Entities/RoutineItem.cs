namespace GymTracker.Domain.Entities;

public sealed class RoutineItem
{
    public long Id { get; private set; }
    public long RoutineId { get; private set; }
    public long ExerciseId { get; private set; }
    public int Order { get; private set; }
    public int TargetSets { get; private set; }
    public decimal? TargetWeightKg { get; private set; }
    public int? TargetReps { get; private set; }
    public int? TargetDurationSeconds { get; private set; }

    private RoutineItem(
        long id,
        long routineId,
        long exerciseId,
        int order,
        int targetSets,
        decimal? targetWeightKg,
        int? targetReps,
        int? targetDurationSeconds)
    {
        Id = id;
        RoutineId = routineId;
        ExerciseId = exerciseId;
        Order = order;
        TargetSets = targetSets;
        TargetWeightKg = targetWeightKg;
        TargetReps = targetReps;
        TargetDurationSeconds = targetDurationSeconds;
    }

    internal static RoutineItem Create(
        long exerciseId,
        int order,
        int targetSets,
        decimal? targetWeightKg,
        int? targetReps,
        int? targetDurationSeconds)
    {
        Validate(exerciseId, order, targetSets, targetWeightKg, targetReps, targetDurationSeconds);

        return new RoutineItem(
            0,
            0,
            exerciseId,
            order,
            targetSets,
            targetWeightKg,
            targetReps,
            targetDurationSeconds);
    }

    public static RoutineItem Reconstitute(
        long id,
        long routineId,
        long exerciseId,
        int order,
        int targetSets,
        decimal? targetWeightKg,
        int? targetReps,
        int? targetDurationSeconds)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id));
        }

        if (routineId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(routineId));
        }

        Validate(exerciseId, order, targetSets, targetWeightKg, targetReps, targetDurationSeconds);

        return new RoutineItem(
            id,
            routineId,
            exerciseId,
            order,
            targetSets,
            targetWeightKg,
            targetReps,
            targetDurationSeconds);
    }

    internal void Update(
        long exerciseId,
        int order,
        int targetSets,
        decimal? targetWeightKg,
        int? targetReps,
        int? targetDurationSeconds)
    {
        Validate(exerciseId, order, targetSets, targetWeightKg, targetReps, targetDurationSeconds);

        ExerciseId = exerciseId;
        Order = order;
        TargetSets = targetSets;
        TargetWeightKg = targetWeightKg;
        TargetReps = targetReps;
        TargetDurationSeconds = targetDurationSeconds;
    }

    private static void Validate(
        long exerciseId,
        int order,
        int targetSets,
        decimal? targetWeightKg,
        int? targetReps,
        int? targetDurationSeconds)
    {
        if (exerciseId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(exerciseId));
        }

        if (order <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(order));
        }

        if (targetSets <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(targetSets));
        }

        if (targetWeightKg < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(targetWeightKg));
        }

        if (targetReps <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(targetReps));
        }

        if (targetDurationSeconds <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(targetDurationSeconds));
        }
    }
}