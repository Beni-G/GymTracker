namespace GymTracker.Infrastructure.Persistence.Entities;

public sealed class CategoryEntity
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
