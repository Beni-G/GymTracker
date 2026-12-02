namespace GymTracker.Infrastructure.Persistence.Entities;

public sealed class WorkoutSetEntity
{
    public long Id { get; set; }
    public long WorkoutSessionId { get; set; }
    public long ExerciseId { get; set; }
    public int SetNumber { get; set; }
    public decimal? WeightKg { get; set; }
    public int? Reps { get; set; }
    public int? DurationSeconds { get; set; }
    public string? Notes { get; set; }
}