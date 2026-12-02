using GymTracker.Domain.Enums;
using GymTracker.Domain.ValueObjects;

namespace GymTracker.Domain.Inputs;

public sealed record WorkoutSetDraft(
    long? Id,
    long ExerciseId,
    TrackingType TrackingType,
    int SetNumber,
    SetPerformance Performance,
    string? Notes = null);