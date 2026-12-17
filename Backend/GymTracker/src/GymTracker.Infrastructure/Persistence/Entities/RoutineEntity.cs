using GymTracker.Infrastructure.Persistence.Entities.BaseTypes;

namespace GymTracker.Infrastructure.Persistence.Entities;

public sealed class RoutineEntity : UserOwnedDbEntity
{
    public string Name { get; set; } = string.Empty;
    public bool IsArchived { get; set; }
    public List<RoutineItemEntity> Items { get; set; } = [];
}
