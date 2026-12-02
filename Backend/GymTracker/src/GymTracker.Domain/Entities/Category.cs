namespace GymTracker.Domain.Entities;

public sealed class Category
{
    public long Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    private Category(long id, string name)
    {
        Id = id;
        Name = name;
    }

    public static Category Create(string name)
    {
        var normalizedName = ValidateAndNormalizeName(name);
        return new Category(0, normalizedName);
    }

    public static Category Reconstitute(long id, string name)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Id must be greater than zero.");
        }

        return new Category(id, name.Trim());
    }

    public void Rename(string name)
    {
        Name = ValidateAndNormalizeName(name);
    }

    private static string ValidateAndNormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Category name is required.", nameof(name));
        }

        return name.Trim();
    }
}