using GymTracker.Domain.Entities.BaseTypes;

namespace GymTracker.Domain.Entities;

public sealed class Category : UserOwnedEntity
{
    public string Name { get; private set; }

    private Category(long id, long userId, string name) : base(id, userId)
    {
        Name = name;
    }

    public static Category Create(long userId, string name)
    {
        var normalizedName = EnsureRequiredText(name, nameof(name), "Category name is required.", maxLength: 100);
        return new Category(0, userId, normalizedName);
    }

    public static Category Reconstitute(long id, long userId, string name)
    {
        var validId = EnsureValidPersistedId(id, nameof(id));
        var normalizedName = EnsureRequiredText(name, nameof(name), "Category name is required.", maxLength: 100);
        return new Category(validId, userId, normalizedName);
    }

    public void Rename(string name)
    {
        Name = EnsureRequiredText(name, nameof(name), "Category name is required.", maxLength: 100);
    }
}