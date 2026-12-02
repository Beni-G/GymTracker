namespace GymTracker.Infrastructure.Persistence.Entities;

public sealed class RoutineItemEntity
{
    public long Id { get; set; }
    public long RoutineId { get; set; }
    public long ExerciseId { get; set; }
    public int Order { get; set; }
    public int TargetSets { get; set; }
    public decimal? TargetWeightKg { get; set; }
    public int? TargetReps { get; set; }
    public int? TargetDurationSeconds { get; set; }
}