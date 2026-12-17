using GymTracker.Domain.Enums;
using GymTracker.Infrastructure.Persistence.Entities.BaseTypes;

namespace GymTracker.Infrastructure.Persistence.Entities;

public sealed class ExerciseEntity : UserOwnedDbEntity
{
    public string Name { get; set; } = string.Empty;
    public long CategoryId { get; set; }
    public TrackingType TrackingType { get; set; }
    public string? DefaultNotes { get; set; }
}