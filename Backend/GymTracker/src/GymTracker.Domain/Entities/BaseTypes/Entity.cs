namespace GymTracker.Domain.Entities.BaseTypes;

public abstract class Entity
{
    public long Id { get; protected set; }

    protected Entity(long id)
    {
        Id = id;
    }

    protected static long EnsureValidPersistedId(long id, string paramName = "id")
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(paramName, "Id must be greater than zero.");
        }

        return id;
    }

    protected static string EnsureRequiredText(string value, string paramName, string message, int? maxLength = null)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(message, paramName);
        }

        var trimmed = value.Trim();
        if (maxLength.HasValue && trimmed.Length > maxLength.Value)
        {
            throw new ArgumentException($"{message} Must be at most {maxLength.Value} characters.", paramName);
        }

        return trimmed;
    }

    protected static long EnsureValidForeignKeyId(long id, string paramName, string? message = null)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(
                paramName,
                message ?? $"{paramName} must be greater than zero.");
        }

        return id;
    }

    protected static long? EnsureValidNullableForeignKeyId(long? id, string paramName, string? message = null)
    {
        if (id.HasValue && id.Value <= 0)
        {
            throw new ArgumentOutOfRangeException(
                paramName,
                message ?? $"{paramName} must be greater than zero when provided.");
        }

        return id;
    }
}
