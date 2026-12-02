using GymTracker.Domain.Enums;

namespace GymTracker.Api.Contracts.Exercises;

public sealed record ExerciseResponse(
    long Id,
    string Name,
    long CategoryId,
    TrackingType TrackingType,
    string? DefaultNotes);

public sealed record CreateExerciseRequest(
    string Name,
    long CategoryId,
    TrackingType TrackingType,
    string? DefaultNotes = null);

public sealed record UpdateExerciseRequest(
    string Name,
    long CategoryId,
    TrackingType TrackingType,
    string? DefaultNotes = null);