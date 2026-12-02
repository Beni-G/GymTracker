namespace GymTracker.Api.Contracts.WorkoutSessions;

public sealed record WorkoutSetResponse(
    long Id,
    long WorkoutSessionId,
    long ExerciseId,
    string ExerciseName,
    int SetNumber,
    decimal? WeightKg,
    int? Reps,
    int? DurationSeconds,
    string? Notes);

public sealed record WorkoutSessionResponse(
    long Id,
    DateOnly WorkoutDate,
    long? RoutineId,
    string? Notes,
    IReadOnlyList<WorkoutSetResponse> Sets);

public sealed record CreateWorkoutSessionRequest(
    DateOnly WorkoutDate,
    long? RoutineId = null,
    string? Notes = null);

public sealed record WorkoutSetInput(
    long? Id,
    long ExerciseId,
    int SetNumber,
    decimal? WeightKg = null,
    int? Reps = null,
    int? DurationSeconds = null,
    string? Notes = null);

public sealed record UpdateWorkoutSessionRequest(
    DateOnly WorkoutDate,
    long? RoutineId,
    string? Notes,
    IReadOnlyList<WorkoutSetInput> Sets);