using GymTracker.Infrastructure.Persistence.Entities.BaseTypes;

namespace GymTracker.Infrastructure.Persistence.Entities;

public sealed class CategoryEntity: UserOwnedDbEntity
{
    public string Name { get; set; } = string.Empty;
}
