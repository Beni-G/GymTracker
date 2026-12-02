using System;
using GymTracker.Domain.Enums;
using GymTracker.Domain.ValueObjects;

namespace GymTracker.Domain.Entities;

public sealed class WorkoutSet
{
    public long Id { get; private set; }
    public long WorkoutSessionId { get; private set; }
    public long ExerciseId { get; private set; }
    public int SetNumber { get; private set; }
    public decimal? WeightKg { get; private set; }
    public int? Reps { get; private set; }
    public int? DurationSeconds { get; private set; }
    public string? Notes { get; private set; }

    private WorkoutSet(
        long id,
        long workoutSessionId,
        long exerciseId,
        int setNumber,
        decimal? weightKg,
        int? reps,
        int? durationSeconds,
        string? notes)
    {
        Id = id;
        WorkoutSessionId = workoutSessionId;
        ExerciseId = exerciseId;
        SetNumber = setNumber;
        WeightKg = weightKg;
        Reps = reps;
        DurationSeconds = durationSeconds;
        Notes = notes;
    }

    internal static WorkoutSet Create(
        long exerciseId,
        TrackingType trackingType,
        int setNumber,
        SetPerformance performance,
        string? notes)
    {
        var (weightKg, reps, durationSeconds) = ValidateAndExtract(
            exerciseId,
            trackingType,
            setNumber,
            performance);

        return new WorkoutSet(
            0,
            0,
            exerciseId,
            setNumber,
            weightKg,
            reps,
            durationSeconds,
            NormalizeNotes(notes));
    }

    public static WorkoutSet Reconstitute(
        long id,
        long workoutSessionId,
        long exerciseId,
        int setNumber,
        decimal? weightKg,
        int? reps,
        int? durationSeconds,
        string? notes)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id));
        }

        if (workoutSessionId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(workoutSessionId));
        }

        if (exerciseId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(exerciseId));
        }

        if (setNumber <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(setNumber));
        }

        return new WorkoutSet(
            id,
            workoutSessionId,
            exerciseId,
            setNumber,
            weightKg,
            reps,
            durationSeconds,
            NormalizeNotes(notes));
    }

    internal void Update(
        long exerciseId,
        TrackingType trackingType,
        int setNumber,
        SetPerformance performance,
        string? notes)
    {
        var (weightKg, reps, durationSeconds) = ValidateAndExtract(
            exerciseId,
            trackingType,
            setNumber,
            performance);

        ExerciseId = exerciseId;
        SetNumber = setNumber;
        WeightKg = weightKg;
        Reps = reps;
        DurationSeconds = durationSeconds;
        Notes = NormalizeNotes(notes);
    }

    private static (decimal? WeightKg, int? Reps, int? DurationSeconds) ValidateAndExtract(
        long exerciseId,
        TrackingType trackingType,
        int setNumber,
        SetPerformance performance)
    {
        if (exerciseId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(exerciseId));
        }

        if (setNumber <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(setNumber));
        }

        return ExtractPerformance(trackingType, performance);
    }

    private static (decimal? WeightKg, int? Reps, int? DurationSeconds) ExtractPerformance(
        TrackingType trackingType,
        SetPerformance performance)
    {
        switch (trackingType, performance)
        {
            case (TrackingType.WeightAndReps, WeightAndRepsSet w):
                return (w.WeightKg, w.Reps, null);

            case (TrackingType.RepsOnly, RepsOnlySet r):
                return (r.AddedWeightKg, r.Reps, null);

            case (TrackingType.Duration, DurationSet d):
                return (d.AddedWeightKg, null, d.DurationSeconds);

            default:
                throw new ArgumentException(
                    $"Performance type does not match tracking type '{trackingType}'.",
                    nameof(performance));
        }
    }

    private static string? NormalizeNotes(string? notes)
    {
        return string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
    }
}