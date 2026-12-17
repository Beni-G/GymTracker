namespace GymTracker.Domain.Entities.BaseTypes;

public abstract class UserOwnedEntity : Entity
{
    public long UserId { get; protected set; }

    protected UserOwnedEntity(long id, long userId) : base(id)
    {
        UserId = EnsureValidUserId(userId);
    }

    protected static long EnsureValidUserId(long userId, string paramName = "userId")
    {
        if (userId <= 0)
        {
            throw new ArgumentOutOfRangeException(paramName, "UserId must be greater than zero.");
        }

        return userId;
    }
}
