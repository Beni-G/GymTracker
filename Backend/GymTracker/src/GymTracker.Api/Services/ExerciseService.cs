using GymTracker.Api.Contracts.Exercises;
using GymTracker.Domain.Entities;
using GymTracker.Domain.Repositories;

namespace GymTracker.Api.Services;

public sealed class ExerciseService(
    IExerciseRepository exerciseRepository,
    ICategoryRepository categoryRepository)
{
    public async Task<IReadOnlyList<ExerciseResponse>> GetAllAsync(
        long userId,
        long? categoryId = null,
        CancellationToken cancellationToken = default)
    {
        var exercises = await exerciseRepository.GetAllAsync(userId, categoryId, cancellationToken);
        return exercises.Select(MapToResponse).ToList();
    }

    public async Task<ExerciseResponse?> GetByIdAsync(
        long userId,
        long id,
        CancellationToken cancellationToken = default)
    {
        var exercise = await exerciseRepository.GetByIdAsync(userId, id, cancellationToken);
        return exercise is null ? null : MapToResponse(exercise);
    }

    public async Task<ExerciseResponse> CreateAsync(
        long userId,
        CreateExerciseRequest request,
        CancellationToken cancellationToken = default)
    {
        await EnsureCategoryExistsAsync(userId, request.CategoryId, cancellationToken);

        var exercise = Exercise.Create(
            userId,
            request.Name,
            request.CategoryId,
            request.TrackingType,
            request.DefaultNotes);

        var createdExercise = await exerciseRepository.AddAsync(exercise, cancellationToken);
        return MapToResponse(createdExercise);
    }

    public async Task<ExerciseResponse?> UpdateAsync(
        long userId,
        long id,
        UpdateExerciseRequest request,
        CancellationToken cancellationToken = default)
    {
        var exercise = await exerciseRepository.GetByIdAsync(userId, id, cancellationToken);
        if (exercise is null)
        {
            return null;
        }

        await EnsureCategoryExistsAsync(userId, request.CategoryId, cancellationToken);

        exercise.Update(
            request.Name,
            request.CategoryId,
            request.TrackingType,
            request.DefaultNotes);

        await exerciseRepository.UpdateAsync(exercise, cancellationToken);
        return MapToResponse(exercise);
    }

    public async Task<bool> DeleteAsync(
        long userId,
        long id,
        CancellationToken cancellationToken = default)
    {
        var existing = await exerciseRepository.GetByIdAsync(userId, id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        await exerciseRepository.DeleteAsync(userId, id, cancellationToken);
        return true;
    }

    private async Task EnsureCategoryExistsAsync(
        long userId,
        long categoryId,
        CancellationToken cancellationToken)
    {
        if (categoryId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(categoryId), "CategoryId must be greater than zero.");
        }

        var category = await categoryRepository.GetByIdAsync(userId, categoryId, cancellationToken);
        if (category is null)
        {
            throw new InvalidOperationException($"Category with ID {categoryId} was not found.");
        }
    }

    private static ExerciseResponse MapToResponse(Exercise exercise) =>
        new(
            exercise.Id,
            exercise.Name,
            exercise.CategoryId,
            exercise.TrackingType,
            exercise.DefaultNotes);
}