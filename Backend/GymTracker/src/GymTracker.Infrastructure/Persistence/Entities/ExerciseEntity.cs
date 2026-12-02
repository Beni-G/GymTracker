using GymTracker.Domain.Enums;

namespace GymTracker.Infrastructure.Persistence.Entities;

public sealed class ExerciseEntity
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public long CategoryId { get; set; }
    public TrackingType TrackingType { get; set; }
    public string? DefaultNotes { get; set; }
}