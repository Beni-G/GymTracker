namespace GymTracker.Api.Contracts.Routines;

public sealed record RoutineItemResponse(
    long Id,
    long RoutineId,
    long ExerciseId,
    string ExerciseName,
    int Order,
    int TargetSets,
    decimal? TargetWeightKg,
    int? TargetReps,
    int? TargetDurationSeconds);

public sealed record RoutineResponse(
    long Id,
    string Name,
    bool IsArchived,
    IReadOnlyList<RoutineItemResponse> Items);

public sealed record CreateRoutineRequest(string Name);

public sealed record RoutineItemInput(
    long? Id,
    long ExerciseId,
    int Order,
    int TargetSets,
    decimal? TargetWeightKg = null,
    int? TargetReps = null,
    int? TargetDurationSeconds = null);

public sealed record UpdateRoutineRequest(
    string Name,
    bool IsArchived,
    IReadOnlyList<RoutineItemInput> Items);