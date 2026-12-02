namespace GymTracker.Infrastructure.Persistence.Entities;

public sealed class WorkoutSessionEntity
{
    public long Id { get; set; }
    public DateOnly WorkoutDate { get; set; }
    public long? RoutineId { get; set; }
    public string? Notes { get; set; }
    public List<WorkoutSetEntity> Sets { get; set; } = [];
}