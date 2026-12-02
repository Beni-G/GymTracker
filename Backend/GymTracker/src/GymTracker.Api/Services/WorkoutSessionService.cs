using GymTracker.Api.Contracts.WorkoutSessions;
using GymTracker.Domain.Entities;
using GymTracker.Domain.Enums;
using GymTracker.Domain.Inputs;
using GymTracker.Domain.Repositories;
using GymTracker.Domain.ValueObjects;

namespace GymTracker.Api.Services;

public sealed class WorkoutSessionService(
    IWorkoutSessionRepository workoutSessionRepository,
    IExerciseRepository exerciseRepository,
    IRoutineRepository routineRepository)
{
    public async Task<IReadOnlyList<WorkoutSessionResponse>> GetByDateRangeAsync(
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        CancellationToken cancellationToken = default)
    {
        var sessions = await workoutSessionRepository.GetByDateRangeAsync(fromDate, toDate, cancellationToken);
        return await MapToResponsesAsync(sessions, cancellationToken);
    }

    public async Task<WorkoutSessionResponse?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        var session = await workoutSessionRepository.GetByIdAsync(id, cancellationToken);
        return session is null ? null : await MapToResponseAsync(session, cancellationToken);
    }

    public async Task<WorkoutSessionResponse> CreateAsync(
        CreateWorkoutSessionRequest request,
        CancellationToken cancellationToken = default)
    {
        await ValidateRoutineExistsAsync(request.RoutineId, cancellationToken);

        var session = WorkoutSession.Create(
            request.WorkoutDate,
            request.RoutineId,
            request.Notes);

        var createdWorkoutSession = await workoutSessionRepository.AddAsync(session, cancellationToken);
        return await MapToResponseAsync(createdWorkoutSession, cancellationToken);
    }

    public async Task<WorkoutSessionResponse?> UpdateAsync(
        long id,
        UpdateWorkoutSessionRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.Sets);

        var session = await workoutSessionRepository.GetByIdAsync(id, cancellationToken);
        if (session is null)
        {
            return null;
        }

        await ValidateRoutineExistsAsync(request.RoutineId, cancellationToken);

        var distinctExerciseIds = request.Sets
            .Select(s => s.ExerciseId)
            .Distinct()
            .ToArray();

        var exercises = distinctExerciseIds.Length == 0
            ? []
            : await exerciseRepository.GetByIdsAsync(distinctExerciseIds, cancellationToken);

        var exercisesById = exercises.ToDictionary(e => e.Id);

        foreach (var exerciseId in distinctExerciseIds)
        {
            if (!exercisesById.ContainsKey(exerciseId))
            {
                throw new InvalidOperationException($"Exercise with ID {exerciseId} was not found.");
            }
        }

        var drafts = request.Sets
            .Select(set =>
            {
                var exercise = exercisesById[set.ExerciseId];
                var performance = BuildPerformance(
                    exercise.TrackingType,
                    set.WeightKg,
                    set.Reps,
                    set.DurationSeconds);

                return new WorkoutSetDraft(
                    set.Id,
                    set.ExerciseId,
                    exercise.TrackingType,
                    set.SetNumber,
                    performance,
                    set.Notes);
            })
            .ToList();

        session.Update(
            request.WorkoutDate,
            request.RoutineId,
            request.Notes,
            drafts);

        await workoutSessionRepository.UpdateAsync(session, cancellationToken);

        var updated = await workoutSessionRepository.GetByIdAsync(id, cancellationToken);
        return updated is null ? null : await MapToResponseAsync(updated, cancellationToken);
    }

    public async Task<bool> DeleteAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        var existing = await workoutSessionRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        await workoutSessionRepository.DeleteAsync(id, cancellationToken);
        return true;
    }

    private async Task ValidateRoutineExistsAsync(long? routineId, CancellationToken cancellationToken)
    {
        if (!routineId.HasValue)
        {
            return;
        }

        if (routineId.Value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(routineId));
        }

        var routine = await routineRepository.GetByIdAsync(routineId.Value, cancellationToken);
        if (routine is null)
        {
            throw new InvalidOperationException($"Routine with ID {routineId.Value} was not found.");
        }
    }

    private async Task<WorkoutSessionResponse> MapToResponseAsync(
        WorkoutSession session,
        CancellationToken cancellationToken)
    {
        var responses = await MapToResponsesAsync([session], cancellationToken);
        return responses[0];
    }

    private async Task<IReadOnlyList<WorkoutSessionResponse>> MapToResponsesAsync(
        IReadOnlyList<WorkoutSession> sessions,
        CancellationToken cancellationToken)
    {
        if (sessions.Count == 0)
        {
            return [];
        }

        var exerciseIds = sessions
            .SelectMany(s => s.Sets)
            .Select(set => set.ExerciseId)
            .Distinct()
            .ToArray();

        var exercises = exerciseIds.Length == 0
            ? []
            : await exerciseRepository.GetByIdsAsync(exerciseIds, cancellationToken);

        var exerciseNamesById = exercises.ToDictionary(e => e.Id, e => e.Name);

        return sessions
            .Select(s => MapToResponse(s, exerciseNamesById))
            .ToList();
    }

    private static SetPerformance BuildPerformance(
        TrackingType trackingType,
        decimal? weightKg,
        int? reps,
        int? durationSeconds)
    {
        return trackingType switch
        {
            TrackingType.WeightAndReps => new WeightAndRepsSet(
                weightKg ?? throw new ArgumentException("WeightKg is required for WeightAndReps tracking.", nameof(weightKg)),
                reps ?? throw new ArgumentException("Reps is required for WeightAndReps tracking.", nameof(reps))),

            TrackingType.RepsOnly => new RepsOnlySet(
                reps ?? throw new ArgumentException("Reps is required for RepsOnly tracking.", nameof(reps)),
                weightKg),

            TrackingType.Duration => new DurationSet(
                durationSeconds ?? throw new ArgumentException("DurationSeconds is required for Duration tracking.", nameof(durationSeconds)),
                weightKg),

            _ => throw new ArgumentOutOfRangeException(nameof(trackingType), trackingType, "Unsupported tracking type.")
        };
    }

    private static WorkoutSessionResponse MapToResponse(
        WorkoutSession session,
        IReadOnlyDictionary<long, string> exerciseNamesById) =>
        new(
            session.Id,
            session.WorkoutDate,
            session.RoutineId,
            session.Notes,
            session.Sets
                .OrderBy(s => s.SetNumber)
                .ThenBy(s => s.Id)
                .Select(s => new WorkoutSetResponse(
                    s.Id,
                    s.WorkoutSessionId,
                    s.ExerciseId,
                    exerciseNamesById.GetValueOrDefault(s.ExerciseId, string.Empty),
                    s.SetNumber,
                    s.WeightKg,
                    s.Reps,
                    s.DurationSeconds,
                    s.Notes))
                .ToList());
}