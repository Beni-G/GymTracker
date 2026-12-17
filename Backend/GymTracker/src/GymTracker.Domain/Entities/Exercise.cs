using GymTracker.Domain.Entities.BaseTypes;
using GymTracker.Domain.Enums;

namespace GymTracker.Domain.Entities;

public sealed class Exercise : UserOwnedEntity
{
    public string Name { get; private set; }
    public long CategoryId { get; private set; }
    public TrackingType TrackingType { get; private set; }
    public string? DefaultNotes { get; private set; }

    private Exercise(
        long id,
        long userId,
        string name,
        long categoryId,
        TrackingType trackingType,
        string? defaultNotes) : base(id, userId)
    {
        Name = name;
        CategoryId = EnsureValidForeignKeyId(categoryId, nameof(categoryId), "CategoryId must be greater than zero.");
        TrackingType = trackingType;
        DefaultNotes = defaultNotes;
    }

    public static Exercise Create(
        long userId,
        string name,
        long categoryId,
        TrackingType trackingType,
        string? defaultNotes = null)
    {
        var normalizedName = EnsureRequiredText(name, nameof(name), "Exercise name is required.");
        var validCategoryId = EnsureValidForeignKeyId(categoryId, nameof(categoryId), "CategoryId must be greater than zero.");

        return new Exercise(
            0,
            userId,
            normalizedName,
            validCategoryId,
            trackingType,
            NormalizeNotes(defaultNotes));
    }

    public static Exercise Reconstitute(
        long id,
        long userId,
        string name,
        long categoryId,
        TrackingType trackingType,
        string? defaultNotes)
    {
        var validId = EnsureValidPersistedId(id, nameof(id));
        var normalizedName = EnsureRequiredText(name, nameof(name), "Exercise name is required.");
        var validCategoryId = EnsureValidForeignKeyId(categoryId, nameof(categoryId), "CategoryId must be greater than zero.");

        return new Exercise(
            validId,
            userId,
            normalizedName,
            validCategoryId,
            trackingType,
            NormalizeNotes(defaultNotes));
    }

    public void Update(
        string name,
        long categoryId,
        TrackingType trackingType,
        string? defaultNotes)
    {
        Name = EnsureRequiredText(name, nameof(name), "Exercise name is required.");
        CategoryId = EnsureValidForeignKeyId(categoryId, nameof(categoryId), "CategoryId must be greater than zero.");
        TrackingType = trackingType;
        DefaultNotes = NormalizeNotes(defaultNotes);
    }

    private static string? NormalizeNotes(string? notes)
    {
        return string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
    }
}