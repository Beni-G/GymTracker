using GymTracker.Domain.Entities.BaseTypes;
using GymTracker.Domain.Enums;
using GymTracker.Domain.Inputs;
using GymTracker.Domain.ValueObjects;

namespace GymTracker.Domain.Entities;

public sealed class WorkoutSession : UserOwnedEntity
{
    private readonly List<WorkoutSet> _sets;

    public DateOnly WorkoutDate { get; private set; }
    public long? RoutineId { get; private set; }
    public string? Notes { get; private set; }
    public IReadOnlyCollection<WorkoutSet> Sets => _sets.AsReadOnly();

    private WorkoutSession(
        long id,
        long userId,
        DateOnly workoutDate,
        long? routineId,
        string? notes,
        List<WorkoutSet> sets) : base(id, userId)
    {
        WorkoutDate = workoutDate;
        RoutineId = EnsureValidNullableForeignKeyId(routineId, nameof(routineId), "RoutineId must be greater than zero when provided.");
        Notes = notes;
        _sets = sets;
    }

    public static WorkoutSession Create(
        long userId,
        DateOnly workoutDate,
        long? routineId = null,
        string? notes = null)
    {
        var validRoutineId = EnsureValidNullableForeignKeyId(
            routineId,
            nameof(routineId),
            "RoutineId must be greater than zero when provided.");

        return new WorkoutSession(
            0,
            userId,
            workoutDate,
            validRoutineId,
            NormalizeNotes(notes),
            []);
    }

    public static WorkoutSession Reconstitute(
        long id,
        long userId,
        DateOnly workoutDate,
        long? routineId,
        string? notes,
        IEnumerable<WorkoutSet> sets)
    {
        ArgumentNullException.ThrowIfNull(sets);

        var validId = EnsureValidPersistedId(id, nameof(id));
        var validRoutineId = EnsureValidNullableForeignKeyId(
            routineId,
            nameof(routineId),
            "RoutineId must be greater than zero when provided.");

        return new WorkoutSession(
            validId,
            userId,
            workoutDate,
            validRoutineId,
            NormalizeNotes(notes),
            [.. sets]);
    }

    public void Update(
        DateOnly workoutDate,
        long? routineId,
        string? notes,
        IEnumerable<WorkoutSetDraft> sets)
    {
        ArgumentNullException.ThrowIfNull(sets);
        var validRoutineId = EnsureValidNullableForeignKeyId(
            routineId,
            nameof(routineId),
            "RoutineId must be greater than zero when provided.");

        var drafts = sets.ToList();
        ValidateUniqueExistingIds(drafts.Where(x => x.Id is > 0).Select(x => x.Id!.Value));

        var currentById = _sets.Where(x => x.Id > 0).ToDictionary(x => x.Id);
        var nextSets = new List<WorkoutSet>(drafts.Count);

        foreach (var draft in drafts)
        {
            if (draft.Id is > 0 && currentById.TryGetValue(draft.Id.Value, out var existing))
            {
                existing.Update(
                    draft.ExerciseId,
                    draft.TrackingType,
                    draft.SetNumber,
                    draft.Performance,
                    draft.Notes);
                nextSets.Add(existing);
            }
            else
            {
                nextSets.Add(WorkoutSet.Create(
                    draft.ExerciseId,
                    draft.TrackingType,
                    draft.SetNumber,
                    draft.Performance,
                    draft.Notes));
            }
        }

        WorkoutDate = workoutDate;
        RoutineId = validRoutineId;
        Notes = NormalizeNotes(notes);
        _sets.Clear();
        _sets.AddRange(nextSets);
    }

    public WorkoutSet LogSet(
        long exerciseId,
        TrackingType trackingType,
        int setNumber,
        SetPerformance performance,
        string? notes = null)
    {
        var set = WorkoutSet.Create(exerciseId, trackingType, setNumber, performance, notes);
        _sets.Add(set);
        return set;
    }

    private static void ValidateUniqueExistingIds(IEnumerable<long> ids)
    {
        var list = ids.ToList();
        if (list.Distinct().Count() != list.Count)
        {
            throw new InvalidOperationException("Duplicate workout set IDs are not allowed in a workout session update.");
        }
    }

    private static string? NormalizeNotes(string? notes)
    {
        return string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
    }
}