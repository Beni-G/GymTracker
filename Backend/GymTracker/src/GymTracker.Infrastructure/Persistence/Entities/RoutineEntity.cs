namespace GymTracker.Infrastructure.Persistence.Entities;

public sealed class RoutineEntity
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsArchived { get; set; }
    public List<RoutineItemEntity> Items { get; set; } = [];
}
