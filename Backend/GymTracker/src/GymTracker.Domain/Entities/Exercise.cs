using System;
using System.Collections.Generic;
using System.Text;
using GymTracker.Domain.Enums;

namespace GymTracker.Domain.Entities;

public sealed class Exercise
{
    public long Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public long CategoryId { get; private set; }
    public TrackingType TrackingType { get; private set; }
    public string? DefaultNotes { get; private set; }

    private Exercise(
        long id,
        string name,
        long categoryId,
        TrackingType trackingType,
        string? defaultNotes)
    {
        Id = id;
        Name = name;
        CategoryId = categoryId;
        TrackingType = trackingType;
        DefaultNotes = defaultNotes;
    }

    public static Exercise Create(
        string name,
        long categoryId,
        TrackingType trackingType,
        string? defaultNotes = null)
    {
        if (categoryId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(categoryId));
        }

        return new Exercise(
            0,
            ValidateAndNormalizeName(name),
            categoryId,
            trackingType,
            NormalizeNotes(defaultNotes));
    }

    public static Exercise Reconstitute(
        long id,
        string name,
        long categoryId,
        TrackingType trackingType,
        string? defaultNotes)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id));
        }

        if (categoryId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(categoryId));
        }

        return new Exercise(
            id,
            name.Trim(),
            categoryId,
            trackingType,
            NormalizeNotes(defaultNotes));
    }

    public void Update(
        string name,
        long categoryId,
        TrackingType trackingType,
        string? defaultNotes)
    {
        if (categoryId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(categoryId));
        }

        Name = ValidateAndNormalizeName(name);
        CategoryId = categoryId;
        TrackingType = trackingType;
        DefaultNotes = NormalizeNotes(defaultNotes);
    }

    private static string ValidateAndNormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Exercise name is required.", nameof(name));
        }

        return name.Trim();
    }

    private static string? NormalizeNotes(string? notes)
    {
        return string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
    }
}