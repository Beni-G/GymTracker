using GymTracker.Api.Contracts.Routines;
using GymTracker.Domain.Entities;
using GymTracker.Domain.Repositories;

namespace GymTracker.Api.Services;

public sealed class RoutineService(
    IRoutineRepository routineRepository,
    IExerciseRepository exerciseRepository)
{
    public async Task<IReadOnlyList<RoutineResponse>> GetAllAsync(bool includeArchived = false, CancellationToken cancellationToken = default)
    {
        var routines = await routineRepository.GetAllAsync(includeArchived, cancellationToken);
        return await MapToResponsesAsync(routines, cancellationToken);
    }

    public async Task<RoutineResponse?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var routine = await routineRepository.GetByIdAsync(id, cancellationToken);
        return routine is null ? null : await MapToResponseAsync(routine, cancellationToken);
    }

    public async Task<RoutineResponse> CreateAsync(CreateRoutineRequest request, CancellationToken cancellationToken = default)
    {
        var routine = Routine.Create(request.Name);
        var createdRoutine = await routineRepository.AddAsync(routine, cancellationToken);
        return await MapToResponseAsync(createdRoutine, cancellationToken);
    }

    public async Task<RoutineResponse?> UpdateAsync(
        long id,
        UpdateRoutineRequest request,
        CancellationToken cancellationToken = default)
    {
        var routine = await routineRepository.GetByIdAsync(id, cancellationToken);
        if (routine is null)
        {
            return null;
        }

        foreach (var exerciseId in request.Items.Select(x => x.ExerciseId).Distinct())
        {
            var exists = await exerciseRepository.ExistsAsync(exerciseId, cancellationToken);
            if (!exists)
            {
                throw new InvalidOperationException($"Exercise with ID {exerciseId} was not found.");
            }
        }

        var drafts = request.Items.Select(item => new RoutineItemDraft(
            item.Id,
            item.ExerciseId,
            item.Order,
            item.TargetSets,
            item.TargetWeightKg,
            item.TargetReps,
            item.TargetDurationSeconds));

        routine.Update(request.Name, request.IsArchived, drafts);
        await routineRepository.UpdateAsync(routine, cancellationToken);

        var updated = await routineRepository.GetByIdAsync(id, cancellationToken);
        return updated is null ? null : await MapToResponseAsync(updated, cancellationToken); ;
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var existing = await routineRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        await routineRepository.DeleteAsync(id, cancellationToken);
        return true;
    }

    private async Task<RoutineResponse> MapToResponseAsync(Routine routine, CancellationToken cancellationToken)
    {
        var responses = await MapToResponsesAsync([routine], cancellationToken);
        return responses[0];
    }

    private async Task<IReadOnlyList<RoutineResponse>> MapToResponsesAsync(IReadOnlyList<Routine> routines, CancellationToken cancellationToken)
    {
        if (routines.Count == 0)
        {
            return [];
        }

        var exerciseIds = routines
            .SelectMany(r => r.Items)
            .Select(item => item.ExerciseId)
            .Distinct()
            .ToArray();

        var exercises = exerciseIds.Length == 0
            ? []
            : await exerciseRepository.GetByIdsAsync(exerciseIds, cancellationToken);

        var exerciseNamesById = exercises.ToDictionary(e => e.Id, e => e.Name);

        return routines
            .Select(r => MapToResponse(r, exerciseNamesById))
            .ToList();
    }

    private static RoutineResponse MapToResponse(Routine routine, IReadOnlyDictionary<long, string> exerciseNamesById) =>
        new(
            routine.Id,
            routine.Name,
            routine.IsArchived,
            routine.Items
                .OrderBy(item => item.Order)
                .ThenBy(item => item.Id)
                .Select(item => new RoutineItemResponse(
                    item.Id,
                    item.RoutineId,
                    item.ExerciseId,
                    exerciseNamesById.GetValueOrDefault(item.ExerciseId, string.Empty),
                    item.Order,
                    item.TargetSets,
                    item.TargetWeightKg,
                    item.TargetReps,
                    item.TargetDurationSeconds))
                .ToList());
}